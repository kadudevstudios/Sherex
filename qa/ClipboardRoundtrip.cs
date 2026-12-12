using System.Diagnostics;
using System.Runtime.InteropServices;
using Sherex;

partial class QA
{
    [DllImport("user32.dll")]
    static extern bool OpenClipboard(IntPtr h);

    [DllImport("user32.dll")]
    static extern bool CloseClipboard();

    [DllImport("user32.dll")]
    static extern uint EnumClipboardFormats(uint n);

    [DllImport("user32.dll")]
    static extern IntPtr GetClipboardData(uint n);

    [DllImport("user32.dll")]
    static extern IntPtr SetClipboardData(uint n, IntPtr h);

    [DllImport("user32.dll")]
    static extern bool EmptyClipboard();

    [DllImport("user32.dll")]
    static extern uint GetClipboardSequenceNumber();

    [DllImport("kernel32.dll")]
    static extern IntPtr GlobalAlloc(uint flags, nuint size);

    [DllImport("kernel32.dll")]
    static extern IntPtr GlobalLock(IntPtr h);

    [DllImport("kernel32.dll")]
    static extern bool GlobalUnlock(IntPtr h);

    [DllImport("kernel32.dll")]
    static extern nuint GlobalSize(IntPtr h);

    [DllImport("kernel32.dll")]
    static extern IntPtr GlobalFree(IntPtr h);

    static void Acquire(IntPtr h)
    {
        for (int i = 0; i < 80; i++)
        {
            if (OpenClipboard(h))
                return;
            Thread.Sleep(25);
        }
        throw new Exception("Clipboard busy");
    }

    static Dictionary<uint, byte[]> Snapshot(IntPtr window)
    {
        Acquire(window);
        try
        {
            var result = new Dictionary<uint, byte[]>();
            for (uint id = EnumClipboardFormats(0); id != 0; id = EnumClipboardFormats(id))
            {
                if (id != 1 && id != 7 && id != 13 && id != 15 && id != 16 && id < 0xc000)
                    throw new Exception("Unexpected handle format. Stop.");
                var h = GetClipboardData(id);
                var length = GlobalSize(h);
                if (length == 0 || length > 8 * 1024 * 1024)
                    throw new Exception("Unsupported format. Stop.");
                var p = GlobalLock(h);
                if (p == 0)
                    throw new Exception("Unable to preserve format");
                try
                {
                    var data = new byte[(int)length];
                    Marshal.Copy(p, data, 0, data.Length);
                    result.Add(id, data);
                }
                finally
                {
                    GlobalUnlock(h);
                }
            }
            return result;
        }
        finally
        {
            CloseClipboard();
        }
    }

    static void ClipboardCheck()
    {
        using var form = new Form();
        var original = Snapshot(form.Handle);
        var before = GetClipboardSequenceNumber();
        using var b = new Bitmap(144, 81);
        using (var g = Graphics.FromImage(b))
            g.Clear(Color.DarkOrange);
        if (before != GetClipboardSequenceNumber())
            throw new Exception("clipboard changed");
        Shell.Copy(b);
        uint stamp = GetClipboardSequenceNumber();
        try
        {
            using var img = Clipboard.GetImage() ?? throw new Exception("no image");
            using var copy = new Bitmap(img);
            if (copy.Size != b.Size || copy.GetPixel(6, 6).ToArgb() != Color.DarkOrange.ToArgb())
                throw new Exception("pixel mismatch");
            Console.WriteLine("PASS Win32 clipboard RGB and dimensions");
            var info = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false };
            info.ArgumentList.Add("paste");
            using var receiver = Process.Start(info)!;
            if (!receiver.WaitForExit(10000) || receiver.ExitCode != 0)
                throw new Exception("receiver failed");
        }
        finally
        {
            Acquire(form.Handle);
            try
            {
                if (stamp != GetClipboardSequenceNumber())
                    throw new Exception("Clipboard changed by another application. No overwrite.");
                if (!EmptyClipboard())
                    throw new Exception("restore failed");
                foreach (var (id, data) in original)
                {
                    var h = GlobalAlloc(2, (nuint)data.Length);
                    var p = GlobalLock(h);
                    if (p == 0)
                        throw new Exception("allocation failed");
                    Marshal.Copy(data, 0, p, data.Length);
                    GlobalUnlock(h);
                    if (SetClipboardData(id, h) == 0)
                    {
                        GlobalFree(h);
                        throw new Exception("format restore failed");
                    }
                }
            }
            finally
            {
                CloseClipboard();
            }
            var check = Snapshot(form.Handle);
            if (
                !original.All(k =>
                    check.TryGetValue(k.Key, out var data) && data.SequenceEqual(k.Value)
                )
            )
                throw new Exception("restore mismatch");
            Console.WriteLine("PASS clipboard original formats and bytes restored");
        }
    }

    static void Paste()
    {
        using var window = new Form
        {
            Text = "SHEREX QA • Paste receiver",
            Width = 360,
            Height = 200,
        };
        using var rich = new RichTextBox { Dock = DockStyle.Fill };
        window.Controls.Add(rich);
        window.Show();
        rich.Focus();
        rich.Paste();
        Pump(240);
        if (rich.Rtf?.Contains(@"\pict") == true || rich.Rtf?.Contains(@"\object") == true)
            Console.WriteLine("PASS WinForms RichTextBox.Paste in separate process");
        else
            throw new Exception("RichTextBox did not embed a picture");
        var doc = new System.Windows.Controls.RichTextBox();
        doc.Paste();
        using var ms = new System.IO.MemoryStream();
        new System.Windows.Documents.TextRange(
            doc.Document.ContentStart,
            doc.Document.ContentEnd
        ).Save(ms, System.Windows.DataFormats.XamlPackage);
        using var archive = new System.IO.Compression.ZipArchive(ms);
        if (
            !archive.Entries.Any(e =>
                e.FullName.Contains("Image", StringComparison.OrdinalIgnoreCase)
            )
        )
            throw new Exception("WPF paste did not embed an image");
        Console.WriteLine("PASS WPF rich text paste in separate process");
    }
}
