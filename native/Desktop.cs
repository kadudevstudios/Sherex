using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Sherex;

public static class Desktop
{
    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr h, out RECT r);

    [DllImport("user32.dll")]
    static extern void mouse_event(uint flags, int x, int y, int delta, UIntPtr info);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint key);

    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr h, int id);

    [DllImport("dwmapi.dll")]
    static extern int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out RECT rect, int size);

    struct RECT
    {
        public int L,
            T,
            R,
            B;
    }

    public static Rectangle Active()
    {
        var window = GetForegroundWindow();
        if (
            window == 0
            || (
                DwmGetWindowAttribute(window, 9, out var a, Marshal.SizeOf<RECT>()) != 0
                && !GetWindowRect(window, out a)
            )
        )
            throw new Exception("Janela indisponível");
        var bounds = Rectangle.Intersect(
            SystemInformation.VirtualScreen,
            Rectangle.FromLTRB(a.L, a.T, a.R, a.B)
        );
        if (bounds.Width < 1 || bounds.Height < 1)
            throw new Exception("Janela fora da tela");
        return bounds;
    }

    public static Bitmap Snap(Rectangle r)
    {
        MediaPaths.Size(r.Width, r.Height);
        var b = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppRgb);
        try
        {
            using var g = Graphics.FromImage(b);
            g.CopyFromScreen(r.Location, Point.Empty, r.Size);
            return b;
        }
        catch
        {
            b.Dispose();
            throw;
        }
    }

    public static Rectangle Between(Point a, Point b) =>
        Rectangle.FromLTRB(
            Math.Min(a.X, b.X),
            Math.Min(a.Y, b.Y),
            Math.Max(a.X, b.X),
            Math.Max(a.Y, b.Y)
        );

    public static Rectangle Select()
    {
        using var f = new Selector();
        return f.ShowDialog() == DialogResult.OK ? f.Area : Rectangle.Empty;
    }

    public static (uint, uint) Parse(string s)
    {
        var k = (Keys)(
            new KeysConverter().ConvertFromInvariantString(s.Replace("Control+", "Ctrl+"))
            ?? Keys.None
        );
        if (
            (k & Keys.KeyCode)
                is Keys.None
                    or Keys.ShiftKey
                    or Keys.Menu
                    or Keys.ControlKey
                    or Keys.LWin
                    or Keys.RWin
            || (int)(k & Keys.KeyCode) > 254
        )
            throw new Exception(s);
        return (
            (uint)(
                0x4000
                | ((k & Keys.Control) != 0 ? 2 : 0)
                | ((k & Keys.Shift) != 0 ? 4 : 0)
                | ((k & Keys.Alt) != 0 ? 1 : 0)
            ),
            (uint)(k & Keys.KeyCode)
        );
    }

    public static string[] Bind(IntPtr h, string[] keys)
    {
        for (int i = 0; i < 5; i++)
            UnregisterHotKey(h, 100 + i);
        var bad = new List<string>();
        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] == "")
                continue;
            try
            {
                var (m, k) = Parse(keys[i]);
                if (!RegisterHotKey(h, 100 + i, m, k))
                    bad.Add(keys[i]);
            }
            catch
            {
                bad.Add(keys[i]);
            }
        }
        return bad.ToArray();
    }

    public static int Match(Bitmap a, Bitmap b)
    {
        for (int d = 0; d < a.Height * 3 / 4; d++)
        {
            int diff = 0;
            for (int j = 1; j <= 12 && diff < 4; j++)
            for (int i = 1; i <= 12; i++)
            {
                int x = i * a.Width / 13,
                    y = j * (a.Height - d) / 13;
                if (a.GetPixel(x, y + d) != b.GetPixel(x, y))
                    diff++;
            }
            if (diff < 4)
                return d;
        }
        return -1;
    }

    public static async Task<Bitmap> Scroll(Rectangle r)
    {
        if (r.Height < 100)
            throw new Exception("Selecione uma área maior");
        var old = Cursor.Position;
        var center = new Point(r.Left + r.Width / 2, r.Top + r.Height / 2);
        var parts = new List<Bitmap>();
        int height = r.Height;
        try
        {
            Cursor.Position = center;
            await Task.Delay(250);
            parts.Add(Snap(r));
            for (int i = 0; i < 12 && Cursor.Position == center && height + r.Height < 24000; i++)
            {
                mouse_event(0x800, 0, 0, -120, 0);
                await Task.Delay(520);
                using var next = Snap(r);
                int dy = Match(parts[0], next);
                if (dy == 0)
                    break;
                if (dy < 0)
                    throw new Exception(
                        "Rolagem incompatível. Exclua barras fixas e animações da seleção."
                    );
                parts.Add(
                    next.Clone(new Rectangle(0, r.Height - dy, r.Width, dy), next.PixelFormat)
                );
                height += dy;
                MediaPaths.Size(r.Width, height);
                if (i == 0)
                    parts[0] = Replace(parts[0], next, parts);
                else
                {
                    parts[0].Dispose();
                    parts[0] = new Bitmap(next);
                }
            }
            if (parts.Count < 2)
                throw new Exception(
                    "A página não rolou ou não foi possível identificar a sobreposição."
                );
            MediaPaths.Size(r.Width, height);
            var output = new Bitmap(r.Width, height);
            using var g = Graphics.FromImage(output);
            int top = 0;
            foreach (var part in parts.Skip(1))
            {
                g.DrawImageUnscaled(part, 0, top);
                top += part.Height;
            }
            return output;
        }
        finally
        {
            foreach (var b in parts)
                b.Dispose();
            if (Cursor.Position == center)
                Cursor.Position = old;
        }
    }

    static Bitmap Replace(Bitmap first, Bitmap next, List<Bitmap> parts)
    {
        parts.Insert(1, first);
        return new Bitmap(next);
    }
}

class Selector : Form
{
    readonly Rectangle desktop = SystemInformation.VirtualScreen;
    readonly Bitmap frame;

    public Bitmap Crop() => frame.Clone(selection, frame.PixelFormat);

    bool zoom;
    Point? start;
    Point cursor;
    Rectangle selection;
    public Rectangle Area
    {
        get
        {
            var r = selection;
            r.Offset(desktop.Location);
            return r;
        }
    }

    public Selector()
    {
        Rectangle active;
        try { active = Desktop.Active(); }
        catch (Exception) { active = Rectangle.Empty; }
        frame = Desktop.Snap(desktop);
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = desktop;
        AutoScaleMode = AutoScaleMode.None;
        TopMost = true;
        ShowInTaskbar = false;
        DoubleBuffered = true;
        Cursor = Cursors.Cross;
        Shown += (_, _) =>
        {
            Bounds = desktop;
            Activate();
        };
        DpiChanged += (_, _) =>
            BeginInvoke(() =>
            {
                if (!IsDisposed)
                    Bounds = desktop;
            });
        MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Right)
            {
                Close();
                return;
            }
            if (e.Clicks > 1 && selection.Contains(e.Location))
            {
                Accept();
                return;
            }
            start = e.Location;
        };
        MouseMove += (_, e) =>
        {
            cursor = e.Location;
            if (start.HasValue)
                selection = Rectangle.Intersect(
                    ClientRectangle,
                    Desktop.Between(start.Value, cursor)
                );
            Invalidate();
        };
        MouseUp += (_, e) =>
        {
            if (start.HasValue)
            {
                selection = Rectangle.Intersect(
                    ClientRectangle,
                    Desktop.Between(start.Value, e.Location)
                );
                Invalidate();
            }
            start = null;
        };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.W or Keys.M)
            {
                var area = e.KeyCode == Keys.W ? active : Screen.FromPoint(System.Windows.Forms.Cursor.Position).Bounds;
                if (area.IsEmpty) return;
                area.Offset(-desktop.X, -desktop.Y);
                start = null;
                selection = Rectangle.Intersect(area, ClientRectangle);
                Invalidate();
            }
            if (selection.Width >= 2 && selection.Height >= 2 && e.KeyCode is Keys.Left or Keys.Right or Keys.Up or Keys.Down)
            {
                int step = e.Control ? 10 : 1;
                int dx = e.KeyCode == Keys.Left ? -step : e.KeyCode == Keys.Right ? step : 0;
                int dy = e.KeyCode == Keys.Up ? -step : e.KeyCode == Keys.Down ? step : 0;
                if (e.Shift)
                    selection.Size = new Size(Math.Clamp(selection.Width + dx, 2, ClientSize.Width - selection.X),
                        Math.Clamp(selection.Height + dy, 2, ClientSize.Height - selection.Y));
                else
                    selection.Location = new Point(Math.Clamp(selection.X + dx, 0, ClientSize.Width - selection.Width),
                        Math.Clamp(selection.Y + dy, 0, ClientSize.Height - selection.Height));
                Invalidate();
            }
            if (e.KeyCode == Keys.Z)
            {
                zoom = !zoom;
                Invalidate();
            }
            if (e.KeyCode == Keys.Escape)
                Close();
            if (e.KeyCode == Keys.Enter)
                Accept();
        };
    }

    void Accept()
    {
        if (selection.Width > 1 && selection.Height > 1)
            DialogResult = DialogResult.OK;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            frame.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.DrawImageUnscaled(frame, 0, 0);
        using var shade = new SolidBrush(Color.FromArgb(130, 0, 0, 0));
        g.FillRectangle(shade, ClientRectangle);
        var r = selection;
        if (r.Width > 0 && r.Height > 0)
        {
            g.DrawImage(frame, r, r, GraphicsUnit.Pixel);
            using var p = new Pen(Color.FromArgb(255, 107, 0), 2);
            g.DrawRectangle(p, r);
        }
        using var font = new Font("Segoe UI", 10, FontStyle.Bold);
        var text =
            $"  {cursor.X + desktop.X}, {cursor.Y + desktop.Y}    {r.Width} × {r.Height} px     ↵ OK    Esc ×    Z +    W ▣    M ▤    Shift + ↔  ";
        var size = g.MeasureString(text, font);
        float x = Math.Clamp(cursor.X + 16, 0, Math.Max(0, Width - size.Width)),
            y = Math.Min(cursor.Y + 22, Height - 38);
        if (zoom)
        {
            int zx = Math.Clamp(cursor.X + 20, 0, Width - 126),
                zy = Math.Clamp(cursor.Y - 150, 0, Height - 126);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.DrawImage(
                frame,
                new Rectangle(zx, zy, 125, 125),
                new Rectangle(cursor.X - 12, cursor.Y - 12, 25, 25),
                GraphicsUnit.Pixel
            );
            g.DrawRectangle(Pens.OrangeRed, zx + 60, zy + 60, 5, 5);
        }
        g.FillRectangle(Brushes.Black, x, y, size.Width, 32);
        g.DrawString(text, font, Brushes.White, x, y + 6);
    }
}
