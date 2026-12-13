using System.Diagnostics;
using System.IO;
using Microsoft.Data.Sqlite;
using Sherex;

static class Hardening
{
    static void Assert(bool ok, string name)
    {
        if (!ok)
            throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }

    static void Reject(Action a, string name)
    {
        try
        {
            a();
        }
        catch
        {
            Assert(true, name);
            return;
        }
        throw new Exception(name);
    }

    public static void WaitForSurface(Form f, Rectangle r)
    {
        for (int i = 0; i < 24; i++)
        {
            using var b = Desktop.Snap(r);
            if (
                b.GetPixel(60, 60).ToArgb() == Color.DarkOrange.ToArgb()
                && b.GetPixel(299, 160).ToArgb() == Color.DarkOrange.ToArgb()
            )
                return;
            f.TopMost = false;
            f.TopMost = true;
            f.Activate();
            f.Refresh();
            for (int j = 0; j < 10; j++)
            {
                Application.DoEvents();
                Thread.Sleep(35);
            }
        }
        throw new Exception("Test surface obstructed; no capture saved.");
    }

    public static void Run(Settings s, Rectangle r, Library lib, Form form)
    {
        UpdateChecks.Run();
        Reject(() => MediaPaths.Local(@"C:\a\..\b.png"), "traversal");
        Reject(() => MediaPaths.Local(@"C:\a.png:stream"), "ADS");
        Reject(() => MediaPaths.Local(@"\\server\share\pic.png"), "UNC");
        Reject(() => MediaPaths.Size(10000, 10000), "pixel limit");
        Reject(() => Library.Decode([1, 2, 3]), "invalid bytes");
        Reject(() => Library.Name("COM¹"), "reserved superscript");
        Reject(() => Library.Target(s, "exe"), "unsupported extension");
        Reject(() => (s with { Rate = 0 }).Validate(), "invalid bitrate");
        Reject(() => (s with { Keys = ["ctrl"] }).Validate(), "broken hotkey array");
        Reject(
            () => (s with { Link = "https://name:secret@example.com/" }).Validate(),
            "URL credentials"
        );
        Reject(() => (s with { Link = "file:///C:/test" }).Validate(), "local URL");
        Assert(new Settings().Mic == "" && new Settings().Sound == "", "audio defaults off");
        foreach (var scale in new[] { 100, 125, 150, 175, 200 })
        {
            var p = new Point(-1920, 0);
            var end = new Point(p.X + 640 * scale / 100, 360 * scale / 100);
            var rect = Desktop.Between(end, p);
            Assert(
                rect.Left == -1920
                    && rect.Height == 360 * scale / 100
                    && rect.Width == 640 * scale / 100,
                "physical geometry " + scale
            );
        }
        var active = Desktop.Active();
        Assert(
            active.Width > 0
                && active.Height > 0
                && SystemInformation.VirtualScreen.Contains(active),
            "active bounds"
        );
        using (var b = Desktop.Snap(active))
            Assert(b.Size == active.Size, "active capture");
        var root = Directory.CreateTempSubdirectory("SherexMigration-").FullName;
        var entry = lib.Get(lib.List()[0].Id);
        using (var db = new SqliteConnection("Data Source=" + Path.Combine(root, "library.db")))
        {
            db.Open();
            using var q = db.CreateCommand();
            q.CommandText =
                "CREATE TABLE items(id TEXT PRIMARY KEY,data TEXT); INSERT INTO items VALUES($id,$data)";
            q.Parameters.AddWithValue("$id", entry.Id);
            q.Parameters.AddWithValue(
                "$data",
                System.Text.Json.JsonSerializer.Serialize(entry, Library.Json)
            );
            q.ExecuteNonQuery();
        }
        var migrated = new Library(root);
        Assert(
            migrated.List().Single().Thumb == "" && migrated.Get(entry.Id).Thumb == entry.Thumb,
            "legacy thumbnail migration"
        );
        migrated.Forget(entry);
        Assert(new Library(root).List().Count == 0, "projection deletes");
        Parallel.For(0, 12, i => lib.Set("parallel" + i, i));
        Assert(
            Enumerable.Range(0, 12).All(i => lib.Read<int>("parallel" + i) == i),
            "concurrent sqlite"
        );
        var review = FileReview.Inspect(entry);
        Assert(review.Confirm(lib), "unchanged file accepted");
        var copy = Path.Combine(root, "export" + Path.GetExtension(entry.Path));
        MediaPaths.Export(entry.Path, copy);
        Assert(
            File.ReadAllBytes(copy).SequenceEqual(File.ReadAllBytes(entry.Path)),
            "export contents"
        );
        Reject(() => MediaPaths.Export(entry.Path, copy), "no export overwrite");
        Reject(() => MediaPaths.Export(entry.Path, copy + ".exe"), "reject extension mismatch");
        Assert(!Directory.EnumerateFiles(root, "*.partial").Any(), "export cleanup");
        var date = File.GetLastWriteTimeUtc(entry.Path);
        File.SetLastWriteTimeUtc(entry.Path, date.AddMinutes(-1));
        Reject(() => review.Confirm(lib), "same-size change during review");
        File.SetLastWriteTimeUtc(entry.Path, date);
        var moved = entry.Path + ".held";
        File.Move(entry.Path, moved);
        try
        {
            var missingReview = FileReview.Inspect(entry);
            Assert(!missingReview.Confirm(lib), "missing can only be forgotten");
            File.Move(moved, entry.Path);
            Reject(() => missingReview.Confirm(lib), "reappearing file cannot be recycled");
        }
        finally
        {
            if (File.Exists(moved))
                File.Move(moved, entry.Path);
        }
        Reject(() => Desktop.Parse("ShiftKey"), "modifier hotkey");
        migrated.Set("clips", new object[] { null });
        Reject(() => migrated.Clips(), "malformed clipboard list");
        migrated.Set("clips", new[] { "QA" });
        Assert(migrated.Clips().Single() == "QA", "manual clipboard persistence");
        var count = lib.List().Count;
        var files = Directory.GetFiles(s.Folder).Length;
        var early = new Recorder(r, s, lib);
        early.Pause();
        Assert(early.Paused && !early.Clock.IsRunning, "pause before encoder startup");
        early.Pause();
        Assert(!early.Paused && early.Clock.Elapsed == TimeSpan.Zero, "resume waits for encoder");
        early.Stop(true);
        Assert(early.Run().GetAwaiter().GetResult() == null && lib.List().Count == count,
            "cancel before encoder startup");
        var bad = new Recorder(r, s with { Mic = "invalid-device-id" }, lib);
        Reject(() => bad.Run().GetAwaiter().GetResult(), "unavailable mic");
        var missing = new Recorder(r, s with { Sound = "invalid-output-id" }, lib);
        Reject(() => missing.Run().GetAwaiter().GetResult(), "unavailable output");
        WaitForSurface(form, r);
        var rec = new Recorder(r, s, lib);
        var job = Task.Run(rec.Run);
        var path = Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe");
        for (int i = 0; i < 100 && !rec.Clock.IsRunning && !job.IsCompleted; i++)
            Thread.Sleep(30);
        Thread.Sleep(300);
        using var child = Process
            .GetProcessesByName("ffmpeg")
            .Single(p => p.MainModule?.FileName == path);
        child.Kill();
        child.WaitForExit(5000);
        if (!SpinWait.SpinUntil(() => job.IsCompleted, 8000))
            throw new TimeoutException();
        Assert(job.IsFaulted, "unexpected encoder termination");
        rec.Pause();
        Assert(rec.Ending && !rec.Clock.IsRunning, "failed encoder cannot restart clock");
        _ = job.Exception;
        Assert(
            lib.List().Count == count && Directory.GetFiles(s.Folder).Length == files,
            "failed recordings unpublished"
        );
        var paused = new Recorder(r, s, lib);
        var run = Task.Run(paused.Run);
        SpinWait.SpinUntil(() => paused.Clock.IsRunning, 3000);
        Thread.Sleep(290);
        paused.Pause();
        paused.Stop(true);
        paused.Stop();
        paused.Pause();
        Assert(
            run.GetAwaiter().GetResult() == null && lib.List().Count == count,
            "paused cancel idempotence"
        );
    }
}
