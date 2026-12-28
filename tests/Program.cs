using System.IO;
using Sherex;

class Tests
{
    static void Check(bool ok, string label)
    {
        if (!ok)
            throw new Exception(label);
        Console.WriteLine("PASS " + label);
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Contains("--clipboard"))
        {
            IsolatedClipboard.Run();
            return;
        }
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        var root = Directory.CreateTempSubdirectory("SherexTest-").FullName;
        Console.WriteLine(root);
        var lib = new Library(root);
        var s = new Settings
        {
            Folder = Path.Combine(root, "shots"),
            After = "copy",
            Fps = 15,
        };
        lib.Set("settings", s);
        Check(new Library(root).Read<Settings>("settings").After == "copy", "prefs");
        foreach (var bad in new[] { "..", @"..\private", "CON", "a:b", "x.exe" })
        {
            try
            {
                Library.Name(bad);
                throw new Exception("accepted");
            }
            catch (Exception e)
            {
                Check(e.Message != "accepted", "reject " + bad);
            }
        }
        Check(
            Desktop.Between(new Point(10, 30), new Point(-90, -10))
                == new Rectangle(-90, -10, 100, 40),
            "negative coordinates"
        );
        using var f = new Form
        {
            TopMost = true,
            StartPosition = FormStartPosition.CenterScreen,
            ClientSize = new Size(460, 300),
            Text = "SHEREX • Teste de captura e gravação sem áudio",
            BackColor = Color.DarkOrange,
        };
        f.Show();
        f.Activate();
        f.Refresh();
        for (int i = 0; i < 30; i++)
        {
            Application.DoEvents();
            Thread.Sleep(35);
        }
        var area = new Rectangle(f.PointToScreen(new Point(10, 10)), new Size(320, 180));
        Hardening.WaitForSurface(f, area);
        using var snap = Desktop.Snap(area);
        Console.WriteLine(snap.GetPixel(60, 60));
        bool pixels = snap.GetPixel(60, 60).ToArgb() == Color.DarkOrange.ToArgb();
        if (!pixels)
            Console.WriteLine("FAIL region pixels");
        else
            Console.WriteLine("PASS region pixels");
        if (args.Contains("--mic"))
        {
            Microphone.Verify(f, area, s, lib);
            return;
        }
        if (args.Contains("--loopback"))
        {
            Check(pixels, "test area");
            Loopback.Verify(f, area, s, lib);
            return;
        }
        using (var all = Desktop.Snap(SystemInformation.VirtualScreen))
            Check(all.Size == SystemInformation.VirtualScreen.Size, "fullscreen");
        foreach (var screen in Screen.AllScreens)
        {
            using var b = Desktop.Snap(screen.Bounds);
            Check(b.Size == screen.Bounds.Size, screen.DeviceName);
        }
        foreach (var key in s.Keys)
            Console.WriteLine(key + " " + Desktop.Parse(key));
        Check(
            Desktop.Bind(f.Handle, ["Ctrl+Shift+F9", "Ctrl+Shift+F9"]).Length == 1,
            "hotkey conflict"
        );
        Desktop.Bind(f.Handle, []);
        foreach (var format in new[] { "png", "jpg", "webp" })
        {
            var item = lib.Save(snap, s with { Format = format });
            using var read = Library.Load(item.Path);
            Check(read.Size == area.Size, format);
            lib.Rename(item, "test_" + format);
        }
        Check(new Library(root).List().Count == 3, "sqlite");
        var first = lib.List().First();
        lib.Organize(first.Id, true, "  Design '24  ");
        Check(new Library(root).List().First() is { Favorite:true, Collection:"Design '24" }, "organization persisted");
        Check(lib.Get(first.Id).Thumb.Length > 0, "thumbnail retained");
        try { lib.Organize(first.Id, false, new string('a',49)); throw new Exception("length"); }
        catch (InvalidDataException) { Check(lib.Get(first.Id).Favorite, "invalid collection rejected"); }
        lib.Organize(first.Id,false,"");
        Check(!lib.Get(first.Id).Favorite,"unstar");
        using (var card = new Bitmap(780,160))
        {
            using (var g = Graphics.FromImage(card))
            using (var font = new Font("Arial",52))
            {
                g.Clear(Color.White);
                g.DrawString("SHEREX 2026",font, Brushes.Black, 24,28);
            }
            if (Windows.Media.Ocr.OcrEngine.AvailableRecognizerLanguages.Count > 0)
                Check(Task.Run(()=> Vision.Read(card)).GetAwaiter().GetResult().Contains("2026"), "Windows OCR");
            else Console.WriteLine("SKIP Windows OCR language unavailable");
        }
        File.Move(first.Path, first.Path + ".moved");
        Check(lib.List().First().Bytes == -1, "missing");
        lib.Forget(first);
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(lib.State(s)).Length);
        if (pixels)
            foreach (var v in new[] { "mp4", "webm", "gif", "cancel" })
            {
                var rec = new Recorder(area, s with { Video = v == "cancel" ? "mp4" : v }, lib);
                var job = Task.Run(rec.Run);
                Thread.Sleep(700);
                if (job.IsCompleted)
                    job.GetAwaiter().GetResult();
                rec.Pause();
                var t = rec.Clock.Elapsed;
                Thread.Sleep(220);
                Check(t == rec.Clock.Elapsed, "pause");
                rec.Pause();
                Thread.Sleep(650);
                rec.Stop(v == "cancel");
                var e = job.GetAwaiter().GetResult();
                Check(v == "cancel" ? e == null : e.Bytes > 0 && e.Seconds > 0.5, v);
            }
        Hardening.Run(s, area, lib, f);
        Checks.More(snap, lib, s);
        f.Hide();
        UI.Run(root);
        Check(pixels, "visible desktop");
        Console.WriteLine("Done");
    }
}
