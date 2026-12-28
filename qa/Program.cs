using System.Diagnostics;
using System.IO;
using Microsoft.Web.WebView2.WinForms;
using Sherex;

partial class QA
{
    static readonly Process self = Process.GetCurrentProcess();

    static double Ram(Process p)
    {
        p.Refresh();
        return Math.Round(p.WorkingSet64 / 1048576d, 1);
    }

    static void Pump(int ms)
    {
        var t = Stopwatch.StartNew();
        while (t.ElapsedMilliseconds < ms)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
    }

    static double Median(Action action, int n = 15)
    {
        action();
        return Enumerable
            .Range(0, n)
            .Select(_ =>
            {
                var t = Stopwatch.StartNew();
                action();
                return t.Elapsed.TotalMilliseconds;
            })
            .Order()
            .ElementAt(n / 2);
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "encoder")
        {
            var target = Path.Combine(AppContext.BaseDirectory,"ffmpeg.exe");
            if (File.Exists(target)) throw new Exception("Use a clean QA directory");
            try { Shell.InstallEncoder(Environment.ProcessPath!); throw new Exception("unexpected acceptance"); }
            catch (InvalidDataException) { Console.WriteLine("PASS wrong FFmpeg rejected"); }
            Shell.InstallEncoder(Path.GetFullPath(args[1]));
            if (!File.Exists(target) || Directory.EnumerateFiles(AppContext.BaseDirectory).Any(path => path.StartsWith(target + ".", StringComparison.OrdinalIgnoreCase)))
                throw new Exception("encoder setup");
            Console.WriteLine("PASS FFmpeg installed, no staging files");
            return;
        }
        if (args.Contains("updates"))
        {
            var release = Updates.Check(default).GetAwaiter().GetResult();
            Console.WriteLine($"GitHub check OK. Current {Updates.Current}, newer {release?.Tag ?? "none"}");
            return;
        }
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        if (args.Contains("interrupt"))
        {
            Interrupt();
            return;
        }
        if (args.Contains("review"))
        {
            Review();
            return;
        }
        if (args.Contains("clipboard"))
        {
            ClipboardCheck();
            return;
        }
        if (args.Contains("paste"))
        {
            Paste();
            return;
        }
        int seconds = args.Length == 0 ? 12 : int.Parse(args[0]);
        var root = Directory.CreateTempSubdirectory("SherexQA-").FullName;
        Console.WriteLine(
            $"PID {self.Id} cores {Environment.ProcessorCount} version {typeof(Shell).Assembly.GetName().Version}"
        );
        var s = new Settings
        {
            Folder = Path.Combine(root, "captures"),
            Fun = false,
            Tray = false,
            Keys = ["", "", "", "", ""],
        };
        var lib = new Library(root);
        lib.Set("settings", s);
        if (seconds <= 15)
        {
            var launch = Stopwatch.StartNew();
            using var shell = new Shell(root);
            shell.Show();
            var web = (WebView2)shell.Controls[0];
            while (web.CoreWebView2 == null && launch.ElapsedMilliseconds < 15000)
                Pump(20);
            while (true)
            {
                var ready = web.ExecuteScriptAsync("!!document.querySelector('.hero')");
                while (!ready.IsCompleted)
                    Pump(10);
                if (ready.Result == "true")
                    break;
                if (launch.ElapsedMilliseconds > 20000)
                    throw new Exception("startup");
                Pump(30);
            }
            Console.WriteLine($"ready_ms {launch.ElapsedMilliseconds}");
            Pump(2400);
            var cpu = self.TotalProcessorTime;
            var time = Stopwatch.StartNew();
            Pump(3000);
            Console.WriteLine(
                $"idle_host_MB {Ram(self)} cpu_pct {(self.TotalProcessorTime - cpu).TotalMilliseconds / time.Elapsed.TotalMilliseconds / Environment.ProcessorCount * 100:F2}"
            );
            shell.Close();
            Pump(200);
        }
        using var f = new Form
        {
            Text = "SHEREX QA • REC • sem áudio",
            TopMost = true,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(540, 340),
            ClientSize = new Size(660, 385),
            BackColor = Color.DarkOrange,
        };
        int x = 0;
        f.Paint += (_, e) =>
        {
            e.Graphics.FillRectangle(Brushes.MidnightBlue, x, 90, 80, 140);
            e.Graphics.DrawString(
                "SHEREX     TESTE DE GRAVAÇÃO",
                SystemFonts.CaptionFont!,
                Brushes.White,
                20,
                30
            );
        };
        f.Show();
        f.Activate();
        f.Refresh();
        Pump(1600);
        var rect = new Rectangle(f.PointToScreen(new Point(10, 10)), new Size(640, 360));
        for (int attempt = 0; attempt < 25; attempt++)
        {
            using var test = Desktop.Snap(rect);
            if (test.GetPixel(300, 310).ToArgb() == Color.DarkOrange.ToArgb())
                break;
            f.TopMost = false;
            f.TopMost = true;
            f.BringToFront();
            f.Refresh();
            Pump(400);
        }
        using var b = Desktop.Snap(rect);
        Console.WriteLine(b.GetPixel(300, 310));
        if (b.GetPixel(300, 310).ToArgb() != Color.DarkOrange.ToArgb())
            throw new Exception("test window obstructed");
        if (seconds <= 15)
        {
            Console.WriteLine(
                $"capture_ms {Median(() => Desktop.Snap(Screen.PrimaryScreen.Bounds).Dispose()):F2}"
            );
            Console.WriteLine($"png_save_ms {Median(() => lib.Save(b, s)):F2}");
            var entry = lib.List().First();
            using (
                var db = new Microsoft.Data.Sqlite.SqliteConnection(
                    "Data Source=" + Path.Combine(root, "library.db")
                )
            )
            {
                db.Open();
                using var q = db.CreateCommand();
                q.CommandText =
                    "WITH RECURSIVE n(i) AS(VALUES(1) UNION ALL SELECT i+1 FROM n WHERE i<1000) INSERT INTO items SELECT printf('%032x',i),json_set(data,'$.id',printf('%032x',i),'$.path',@root||i||'.png') FROM n,items WHERE id=@id";
                q.Parameters.AddWithValue("@id", entry.Id);
                q.Parameters.AddWithValue("@root", s.Folder + Path.DirectorySeparatorChar);
                q.ExecuteNonQuery();
            }
            Console.WriteLine($"rows {lib.List().Count} list_ms {Median(() => lib.List()):F2}");
        }
        var rec = new Recorder(
            rect,
            s with
            {
                Encoder = args.Contains("nvenc") ? "nvenc" : "cpu",
                Video = args.Contains("webm") ? "webm" : "mp4",
            },
            lib
        );
        var job = Task.Run(rec.Run);
        var sw = Stopwatch.StartNew();
        Process ff = null;
        var start = self.TotalProcessorTime;
        double peak = 0,
            ffpeak = 0,
            childCpu = 0;
        while (sw.Elapsed.TotalSeconds < seconds && !job.IsCompleted)
        {
            x = (int)(sw.Elapsed.TotalMilliseconds / 5) % 550;
            f.Invalidate();
            Pump(32);
            if (ff == null && sw.ElapsedMilliseconds > 400)
                ff = Process
                    .GetProcessesByName("ffmpeg")
                    .FirstOrDefault(p =>
                        p.MainModule?.FileName
                        == Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe")
                    );
            peak = Math.Max(peak, Ram(self));
            if (ff != null && !ff.HasExited)
            {
                ffpeak = Math.Max(ffpeak, Ram(ff));
                childCpu = ff.TotalProcessorTime.TotalSeconds;
            }
            if (seconds > 15 && sw.ElapsedMilliseconds % 10000 < 40)
                Console.WriteLine(
                    $"elapsed {sw.ElapsedMilliseconds} ram {Ram(self)} child {ffpeak}"
                );
        }
        rec.Stop();
        var output = job.GetAwaiter().GetResult() ?? throw new Exception("missing file");
        Console.WriteLine(
            $"rec_MB {peak} ff_MB {ffpeak} cpu_pct {((self.TotalProcessorTime - start).TotalSeconds + childCpu) / sw.Elapsed.TotalSeconds / Environment.ProcessorCount * 100:F2} seconds {output.Seconds:F2} bytes {output.Bytes}"
        );
        Console.WriteLine($"gpu={rec.UsingGpu} {output.Path}");
        ff?.Dispose();
    }
}
