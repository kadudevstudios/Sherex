using System.IO;
using System.Reflection;
using Sherex;

static class Checks
{
    public static void More(Bitmap snap, Library lib, Settings s)
    {
        var formats = Clipboard.GetDataObject()?.GetFormats(false);
        if (formats == null || formats.Length == 0)
        {
            try
            {
                Shell.Copy(snap);
                using var img = Clipboard.GetImage();
                if (img?.Size != snap.Size)
                    throw new Exception("clipboard");
                Console.WriteLine("PASS clipboard");
            }
            finally
            {
                Clipboard.Clear();
            }
        }
        else
            Console.WriteLine("SKIP clipboard (in use)");
        using var top = new Bitmap(100, 200);
        using var second = new Bitmap(100, 200);
        for (int y = 0; y < 200; y++)
        for (int x = 0; x < 100; x++)
        {
            top.SetPixel(x, y, Color.FromArgb(y, 0, 0));
            second.SetPixel(x, y, Color.FromArgb(y + 30, 0, 0));
        }
        if (Desktop.Match(top, second) != 30)
            throw new Exception("stitch");
        Console.WriteLine("PASS scrolling overlap");
        var state = System.Text.Json.JsonSerializer.SerializeToElement(lib.State(s));
        long bytes = Directory.EnumerateFiles(s.Folder).Sum(path => new FileInfo(path).Length);
        if (state.GetProperty("days")[0].GetProperty("size").GetInt64() != bytes)
            throw new Exception("storage");
        Console.WriteLine("PASS measured storage");
        using var timer = new System.Windows.Forms.Timer { Interval = 350 };
        timer.Tick += (_, _) =>
        {
            var form = Application
                .OpenForms.Cast<Form>()
                .Single(f => f.GetType().Name == "Selector");
            timer.Stop();
            void Invoke(string eventName, EventArgs args) =>
                typeof(Control)
                    .GetMethod(eventName, BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(form, [args]);
            Invoke("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 50, 60, 0));
            Invoke("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 1, 370, 240, 0));
            Invoke("OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, 370, 240, 0));
            var properties = form.GetType().GetProperty("Area");
            Rectangle Area() => (Rectangle)properties.GetValue(form);
            var initial = Area();
            Invoke("OnKeyDown", new KeyEventArgs(Keys.Control | Keys.Right));
            Invoke("OnKeyDown", new KeyEventArgs(Keys.Shift | Keys.Up));
            if (Area() != new Rectangle(initial.X + 10, initial.Y, 320, 179))
                throw new Exception("keyboard selection");
            Console.WriteLine("PASS selection move and resize");
            Invoke("OnKeyDown", new KeyEventArgs(Keys.M));
            if (Area() != Screen.FromPoint(Cursor.Position).Bounds)
                throw new Exception("monitor shortcut");
            Console.WriteLine("PASS monitor selection shortcut");
            Invoke("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 50, 60, 0));
            Invoke("OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, 370, 240, 0));
            Invoke("OnKeyDown", new KeyEventArgs(Keys.Enter));
        };
        timer.Start();
        if (Desktop.Select().Size != new Size(320, 180))
            throw new Exception("overlay");
        Console.WriteLine("PASS overlay drag and confirm");
        Console.WriteLine(
            "Audio devices: "
                + Recorder.Devices(NAudio.CoreAudioApi.DataFlow.Render).Length
                + " render, "
                + Recorder.Devices(NAudio.CoreAudioApi.DataFlow.Capture).Length
                + " capture"
        );
    }
}
