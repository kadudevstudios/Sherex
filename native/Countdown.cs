using System.Diagnostics;

namespace Sherex;

sealed class Countdown : Form
{
    protected override bool ShowWithoutActivation => true;
    readonly Button cancel = new() { Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat };

    public Countdown()
    {
        ShowInTaskbar = false;
        TopMost = true;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.FromArgb(24, 24, 24);
        ForeColor = Color.DarkOrange;
        var screen = Screen.FromPoint(Cursor.Position).WorkingArea;
        Bounds = new Rectangle(screen.Right - 240, screen.Top + 15, 225, 42);
        Controls.Add(cancel);
        cancel.Click += (_, _) => Close();
    }

    public async Task<bool> Wait(int seconds, bool english)
    {
        var watch = Stopwatch.StartNew();
        Show();
        while (!IsDisposed && watch.Elapsed.TotalSeconds < seconds)
        {
            cancel.Text =
                $"SHEREX   •   {seconds - (int)watch.Elapsed.TotalSeconds}s     ×  {(english ? "Cancel" : "Cancelar")}";
            await Task.Delay(100);
        }
        return !IsDisposed;
    }
}
