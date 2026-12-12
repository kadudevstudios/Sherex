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
    public Exception? Error;

    public Track(string id, bool loop, string file, Stopwatch clock)
    {
        FileName = file;
        using var en = new MMDeviceEnumerator();
        using var dev = en.GetDevice(id);
        input = loop ? new WasapiLoopbackCapture(dev) : new WasapiCapture(dev);
        writer = new WaveFileWriter(file, input.WaveFormat);
        input.RecordingStopped += (_, e) =>
        {
            if (e.Exception != null)
                Error = e.Exception;
        };
        input.DataAvailable += (_, e) =>
        {
            lock (gate)
            {
                if (done || !clock.IsRunning)
                    return;
                try
                {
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
            if (Clock.IsRunning)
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

    static Process Start(IEnumerable<string> args, bool pipe)
    {
        var p = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe"))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = pipe,
            RedirectStandardError = true,
        };
        foreach (var a in new[] { "-hide_banner", "-loglevel", "error", "-n" }.Concat(args))
            p.ArgumentList.Add(a);
        return Process.Start(p) ?? throw new Exception("FFmpeg");
    }

    public async Task<Item?> Run()
    {
        var file = Library.Target(s, s.Video);
        var tmp = Directory.CreateTempSubdirectory("Sherex-").FullName;
        var tracks = new List<Track>();
        var w = (s.Width == 0 ? rect.Width : s.Width) & ~1;
        var h = (int)Math.Clamp(Math.Round(rect.Height * w / (double)rect.Width / 2), 1, 8192) * 2;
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
                        ? ["-c:v", "libx264", "-preset", "ultrafast"]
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
            var errors = proc.StandardError.ReadToEndAsync();
            lock (state)
            {
                if (!stop)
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
                        throw new Exception(await errors);
                    if (!stop && (!Clock.IsRunning || n > Clock.Elapsed.TotalSeconds * s.Fps))
                    {
                        await Task.Delay(3);
                        continue;
                    }
                    if (!stop || n == 0)
                        g.CopyFromScreen(rect.Location, Point.Empty, rect.Size);
                    else
                    {
                        await stream.WriteAsync(buf);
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
                    await stream.WriteAsync(buf);
                    n++;
                }
            }
            finally
            {
                Clock.Stop();
                try
                {
                    proc.StandardInput.Close();
                }
                finally
                {
                    await proc.WaitForExitAsync();
                    foreach (var track in tracks)
                        track.Dispose();
                }
            }
            if (cancel || n == 0)
                return null;
            if (proc.ExitCode != 0)
                throw new Exception(await errors);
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
                string err = await p.StandardError.ReadToEndAsync();
                await p.WaitForExitAsync();
                if (p.ExitCode != 0)
                    throw new Exception(err);
                stage = combined;
            }
            File.Move(stage, file);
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
