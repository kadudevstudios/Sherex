using System.Diagnostics;
using System.IO;
using NAudio.CoreAudioApi;
using Sherex;

static class Microphone
{
    public static void Verify(Form f, Rectangle rect, Settings s, Library lib)
    {
        using var audio = new MMDeviceEnumerator();
        using var mic = audio.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia);
        f.Text = "SHEREX QA • Teste de microfone • 2 segundos";
        using var label = new Label
        {
            Text = "● REC    MICROFONE    2 s",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.DarkRed,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
        };
        f.Controls.Add(label);
        f.Refresh();
        Application.DoEvents();
        Thread.Sleep(700);
        var rec = new Recorder(rect, s with { Mic = mic.ID }, lib);
        var job = Task.Run(rec.Run);
        for (int i = 0; i < 40 && !job.IsCompleted; i++)
        {
            Application.DoEvents();
            Thread.Sleep(50);
        }
        rec.Stop();
        var e = job.GetAwaiter().GetResult() ?? throw new Exception("empty recording");
        try
        {
            var info = new ProcessStartInfo("ffprobe.exe")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
            };
            foreach (
                var arg in new[]
                {
                    "-v",
                    "error",
                    "-show_entries",
                    "stream=codec_name,channels,sample_rate,duration",
                    "-of",
                    "compact",
                    e.Path,
                }
            )
                info.ArgumentList.Add(arg);
            using var p = Process.Start(info)!;
            var report = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            Console.WriteLine(report);
            if (p.ExitCode != 0 || !report.Contains("codec_name=aac"))
                throw new Exception("Missing audio");
            Console.WriteLine("PASS microphone media stream");
        }
        finally
        {
            File.Delete(e.Path);
            lib.Forget(e);
            Console.WriteLine("Removed QA media");
        }
    }
}
