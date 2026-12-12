using System.ComponentModel;
using System.Runtime.InteropServices;
using Sherex;

static class IsolatedClipboard
{
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern IntPtr CreateWindowStationW(string name, uint flags, uint access, IntPtr attrs);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetProcessWindowStation(IntPtr station);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr GetProcessWindowStation();

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateDesktopW(
        string name,
        IntPtr device,
        IntPtr mode,
        uint flags,
        uint access,
        IntPtr attrs
    );

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetThreadDesktop(IntPtr desktop);

    public static void Run()
    {
        // Dedicated short-lived process. Create-only prevents reuse of an existing clipboard.
        var initial = GetProcessWindowStation();
        var station = CreateWindowStationW(
            "SherexTest-" + Guid.NewGuid().ToString("N"),
            1,
            0x37f,
            0
        );
        if (station == 0 || station == initial || !SetProcessWindowStation(station))
            throw new Win32Exception();
        var desktop = CreateDesktopW("SherexClipboardTest", 0, 0, 0, 0x1ff, 0);
        if (desktop == 0 || !SetThreadDesktop(desktop) || GetProcessWindowStation() != station)
            throw new Win32Exception();
        if (Clipboard.GetDataObject()?.GetFormats().Length > 0)
            throw new Exception("Clipboard is not empty");
        using var source = new Bitmap(48, 32);
        using (var g = Graphics.FromImage(source))
            g.Clear(Color.Coral);
        Shell.Copy(source);
        using var result = new Bitmap(Clipboard.GetImage() ?? throw new Exception("Missing image"));
        if (result.Size != source.Size || result.GetPixel(3, 3).ToArgb() != Color.Coral.ToArgb())
            throw new Exception("Clipboard pixel mismatch");
        Console.WriteLine("PASS isolated Windows clipboard size and RGB");
    }
}
