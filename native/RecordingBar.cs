namespace Sherex;

sealed class RecordingBar : Form
{
    readonly Label elapsed = new()
    {
        ForeColor = Color.OrangeRed,
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Left,
        Width = 125,
        Text = "● REC",
    };
    readonly Button toggle = new()
    {
        Dock = DockStyle.Left,
        Width = 48,
        Text = "Ⅱ",
        FlatStyle = FlatStyle.Flat,
    };
    readonly Button finish = new()
    {
        Dock = DockStyle.Right,
        Width = 55,
        Text = "■",
        FlatStyle = FlatStyle.Flat,
    };

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetWindowDisplayAffinity(IntPtr hwnd, uint affinity);

    public RecordingBar(Recorder job, Action controls)
    {
        elapsed.Cursor = Cursors.Hand;
        elapsed.Click += (_, _) => controls();
        Shown += (_, _) =>
        {
            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041))
                SetWindowDisplayAffinity(Handle, 0x11);
        };
        Text = "SHEREX";
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        ControlBox = false;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = Color.FromArgb(24, 24, 24);
        ForeColor = Color.White;
        ClientSize = new Size(228, 34);
        StartPosition = FormStartPosition.Manual;
        var r = Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = new Point(r.Right - Width - 14, r.Top + 14);
        Controls.AddRange([finish, toggle, elapsed]);
        toggle.Click += (_, _) => job.Pause();
        finish.Click += (_, _) => job.Stop();
        FormClosing += (_, e) =>
        {
            if (e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
        };
    }

    public void Display(Recorder job)
    {
        elapsed.Text =
            (job.Paused ? "Ⅱ " : job.Clock.IsRunning ? "● " : "… ") + job.Clock.Elapsed.ToString(@"hh\:mm\:ss");
        toggle.Text = job.Paused ? "▶" : "Ⅱ";
        toggle.Enabled = finish.Enabled = !job.Ending;
    }
}