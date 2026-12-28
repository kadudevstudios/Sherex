using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace Sherex;

sealed class Track : IDisposable
{
    readonly WasapiCapture input;
    readonly WaveFileWriter writer;
    readonly object gate = new();
    bool done;
    public string FileName { get; }
    public volatile Exception? Error;

    public Track(string id, bool loop, string file, Stopwatch clock)
    {
        FileName = file;
        using var en = new MMDeviceEnumerator();
        using var dev = en.GetDevice(id);
        input = loop ? new WasapiLoopbackCapture(dev) : new WasapiCapture(dev);
        try
        {
            writer = new WaveFileWriter(file, input.WaveFormat);
        }
        catch
        {
            input.Dispose();
            throw;
        }
        input.RecordingStopped += (_, e) =>
        {
            if (e.Exception != null)
                Error = e.Exception;
        };
        input.DataAvailable += (_, e) =>
        {
            lock (gate)
            {
                if (done || Error != null || !clock.IsRunning)
                    return;
                try
                {
                    if (writer.Length > 4_200_000_000L)
                        throw new IOException("Limite da faixa de áudio WAV atingido.");
                    var f = writer.WaveFormat;
                    long gap =
                        (long)(clock.Elapsed.TotalSeconds * f.SampleRate) * f.BlockAlign
                        - writer.Length
                        - e.BytesRecorded;
                    if (gap > f.AverageBytesPerSecond / 10)
                    {
                        var zeros = new byte[f.AverageBytesPerSecond];
                        while (gap > 0)
                        {
                            int n = (int)Math.Min(gap, zeros.Length);
                            writer.Write(zeros, 0, n);
                            gap -= n;
                        }
                    }
                    writer.Write(e.Buffer, 0, e.BytesRecorded);
                }
                catch (Exception ex)
                {
                    Error = ex;
                }
            }
        };
        try
        {
            input.StartRecording();
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (done)
                return;
            done = true;
        }
        try
        {
            input.Dispose();
        }
        finally
        {
            writer.Dispose();
        }
    }
}

public sealed class Recorder(Rectangle rect, Settings s, Library library)
{
    public readonly Stopwatch Clock = new();
    volatile bool stop,
        cancel;
    public bool Ending => stop;
    bool started;
    volatile bool paused;
    public bool Paused => paused;
    readonly object state = new();

    public void Stop(bool discard = false)
    {
        lock (state)
        {
            if (stop)
                return;
            Clock.Stop();
            cancel = discard;
            stop = true;
        }
    }

    public void Pause()
    {
        lock (state)
        {
            if (stop)
                return;
            paused = !paused;
            if (!started)
                return;
            if (paused)
                Clock.Stop();
            else
                Clock.Start();
        }
    }

    public static object[] Devices(DataFlow flow)
    {
        using var en = new MMDeviceEnumerator();
        return en.EnumerateAudioEndPoints(flow, DeviceState.Active)
            .Select(d =>
            {
                using (d)
                    return (object)new { id = d.ID, name = d.FriendlyName };
            })
            .ToArray();
    }

    static async Task<string> Errors(Process process)
    {
        var text = new System.Text.StringBuilder();
        var buffer = new char[2048];
        int n;
        while ((n = await process.StandardError.ReadAsync(buffer)) != 0)
        {
            text.Append(buffer, 0, n);
            if (text.Length > 4096)
                text.Remove(0, text.Length - 4096);
        }
        return text.ToString().Trim();
    }

    static async Task Wait(Process process, TimeSpan timeout)
    {
        try
        {
            await process.WaitForExitAsync().WaitAsync(timeout);
        }
        catch (TimeoutException)
        {
            if (!process.HasExited)
                process.Kill(true);
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(5));
            throw new TimeoutException("FFmpeg não respondeu. Gravação interrompida.");
        }
    }

    static async Task Write(Process process, Stream stream, byte[] bytes)
    {
        try
        {
            await stream.WriteAsync(bytes.AsMemory()).AsTask().WaitAsync(TimeSpan.FromSeconds(15));
        }
        catch (TimeoutException)
        {
            if (!process.HasExited)
                process.Kill(true);
            throw new TimeoutException("FFmpeg parou de consumir os quadros.");
        }
    }

    static Process Start(IEnumerable<string> args, bool pipe)
    {
        var p = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe"))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = pipe,
            RedirectStandardError = true,
        };
        foreach (
            var a in new[]
            {
                "-xerror",
                "-nostdin",
                "-hide_banner",
                "-loglevel",
                "error",
                "-n",
            }.Concat(args)
        )
            p.ArgumentList.Add(a);
        return Process.Start(p) ?? throw new Exception("FFmpeg");
    }

    public static async Task<bool> SupportsNvenc(int width, int height)
    {
        using var proc = Start(["-f","lavfi","-i",$"color=s={width}x{height}","-frames:v","1","-c:v","h264_nvenc","-preset","p4","-f","null","NUL"], false);
        var errors = proc.StandardError.ReadToEndAsync();
        try { await Wait(proc, TimeSpan.FromSeconds(6)); }
        catch (TimeoutException) { return false; }
        await errors;
        return proc.ExitCode == 0;
    }

    public bool UsingGpu => usingGpu;
    volatile bool usingGpu;

    public async Task<Item?> Run()
    {
        if (stop)
            return null;
        if (!File.Exists(Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe")))
            throw new FileNotFoundException(s.Lang == "en"
                ? "Recording requires ffmpeg.exe next to Sherex.exe. Check your installation."
                : "A gravação requer ffmpeg.exe ao lado de Sherex.exe. Confira a instalação.");
        MediaPaths.Size(rect.Width, rect.Height);
        if (rect.Width < 2 || rect.Height < 2 || (long)rect.Width * rect.Height > 50_000_000)
            throw new ArgumentException("Área de gravação inválida.");
        var file = Library.Target(s, s.Video);

        var tracks = new List<Track>();
        var w = (s.Width == 0 ? rect.Width : s.Width) & ~1;
        var h = (int)Math.Clamp(Math.Round(rect.Height * w / (double)rect.Width / 2), 1, 8192) * 2;
        if ((long)w * h > 50_000_000)
            throw new ArgumentException("Resolução muito grande.");
        var tmp = Directory.CreateTempSubdirectory("Sherex-").FullName;
        string stage = Path.Combine(tmp, "frames." + s.Video);
        try
        {
            if (s.Video != "gif")
            {
                if (s.Mic != "")
                    tracks.Add(new Track(s.Mic, false, Path.Combine(tmp, "mic.wav"), Clock));
                if (s.Sound != "")
                    tracks.Add(new Track(s.Sound, true, Path.Combine(tmp, "out.wav"), Clock));
            }
            usingGpu = s.Video == "mp4" && s.Encoder == "nvenc" && await SupportsNvenc(w,h);
            var args = new List<string>
            {
                "-f",
                "rawvideo",
                "-pix_fmt",
                "bgra",
                "-s",
                $"{rect.Width}x{rect.Height}",
                "-r",
                s.Fps.ToString(),
                "-i",
                "pipe:0",
                "-vf",
                $"scale={w}:{h}",
            };
            if (s.Video != "gif")
            {
                args.AddRange(
                    s.Video == "mp4"
                        ? UsingGpu ? ["-c:v", "h264_nvenc", "-preset", "p4", "-cq", "20"] : ["-c:v", "libx264", "-preset", "ultrafast"]
                        : new string[]
                        {
                            "-c:v",
                            "libvpx-vp9",
                            "-deadline",
                            "realtime",
                            "-cpu-used",
                            "8",
                        }
                );
                args.AddRange(["-pix_fmt", "yuv420p", "-b:v", s.Rate + "k"]);
            }
            args.Add(stage);

            using var frame = new Bitmap(rect.Width, rect.Height, PixelFormat.Format32bppRgb);
            using var g = Graphics.FromImage(frame);
            using var preview = new Bitmap(w, h);
            var buf = new byte[checked(rect.Width * rect.Height * 4)];
            long n = 0;
            using var proc = Start(args, true);
            var errors = Errors(proc);
            lock (state)
            {
                started = true;
                if (!stop && !paused)
                    Clock.Start();
            }
            try
            {
                var stream = proc.StandardInput.BaseStream;
                while (!stop || (!cancel && n > 0 && n < Clock.Elapsed.TotalSeconds * s.Fps))
                {
                    foreach (var t in tracks)
                        if (t.Error != null)
                            throw t.Error;
                    if (proc.HasExited)
                        throw new IOException("FFmpeg encerrou antes da parada. " + await errors);
                    if ((Clock.Elapsed.TotalSeconds - n / (double)s.Fps) > 10)
                        throw new IOException(
                            "Codificação atrasada em mais de 10 s. Reduza FPS ou resolução."
                        );
                    if (!stop && (!Clock.IsRunning || n > Clock.Elapsed.TotalSeconds * s.Fps))
                    {
                        await Task.Delay(3);
                        continue;
                    }
                    if (!stop || n == 0)
                        g.CopyFromScreen(rect.Location, Point.Empty, rect.Size);
                    else
                    {
                        await Write(proc, stream, buf);
                        n++;
                        continue;
                    }
                    if (n == 0)
                    {
                        using var pg = Graphics.FromImage(preview);
                        pg.DrawImage(frame, 0, 0, w, h);
                    }
                    var data = frame.LockBits(
                        new Rectangle(Point.Empty, frame.Size),
                        ImageLockMode.ReadOnly,
                        frame.PixelFormat
                    );
                    try
                    {
                        Marshal.Copy(data.Scan0, buf, 0, buf.Length);
                    }
                    finally
                    {
                        frame.UnlockBits(data);
                    }
                    await Write(proc, stream, buf);
                    n++;
                }
            }
            finally
            {
                Stop();
                try
                {
                    proc.StandardInput.Close();
                }
                finally
                {
                    await Wait(proc, TimeSpan.FromSeconds(30));
                    foreach (var track in tracks)
                        track.Dispose();
                }
            }
            if (cancel)
                return null;
            if (proc.ExitCode != 0)
                throw new IOException("Falha no FFmpeg. " + await errors);
            if (n == 0)
                return null;
            foreach (var t in tracks)
                if (t.Error != null)
                    throw t.Error;
            if (tracks.Count > 0)
            {
                string combined = Path.Combine(tmp, "audio." + s.Video);
                var mux = new List<string> { "-i", stage };
                foreach (var t in tracks)
                    mux.AddRange(["-i", t.FileName]);
                mux.AddRange([
                    "-filter_complex",
                    tracks.Count == 2 ? "[1:a][2:a]amix=inputs=2,apad[a]" : "[1:a]apad[a]",
                    "-map",
                    "0:v",
                    "-map",
                    "[a]",
                    "-c:v",
                    "copy",
                    "-c:a",
                    s.Video == "mp4" ? "aac" : "libopus",
                    "-shortest",
                    combined,
                ]);
                using var p = Start(mux, false);
                var reader = Errors(p);
                await Wait(p, TimeSpan.FromSeconds(Math.Max(60, Clock.Elapsed.TotalSeconds / 3)));
                string err = await reader;
                if (p.ExitCode != 0)
                    throw new Exception(err);
                stage = combined;
            }
            if (!stop || new FileInfo(stage).Length == 0)
                throw new IOException("Gravação incompleta.");
            // Copy across volumes into a unique sibling before exposing the final extension.
            var pending = file + "." + Guid.NewGuid().ToString("N") + ".partial";
            try
            {
                File.Move(stage, pending);
                File.Move(pending, file);
            }
            finally
            {
                if (File.Exists(pending))
                    File.Delete(pending);
            }
            return library.Add(
                file,
                preview,
                s.Video == "gif" ? "gif" : "video",
                n / (double)s.Fps
            );
        }
        finally
        {
            foreach (var t in tracks)
                t.Dispose();
            Directory.Delete(tmp, true);
        }
    }
}
