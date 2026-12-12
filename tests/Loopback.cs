using NAudio.CoreAudioApi;
using NAudio.Wave;
using Sherex;

static class Loopback
{
    static bool Idle(MMDevice d)
    {
        var sessions = d.AudioSessionManager.Sessions;
        for (int i = 0; i < sessions.Count; i++)
            if ((int)sessions[i].State == 1)
                return false;
        return d.AudioMeterInformation.MasterPeakValue == 0;
    }

    public static void Verify(Form f, Rectangle rect, Settings s, Library lib)
    {
        using var en = new MMDeviceEnumerator();
        using var normal = en.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        using var chat = en.GetDefaultAudioEndpoint(DataFlow.Render, Role.Communications);
        using var device = en.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
            .FirstOrDefault(d => d.ID != normal.ID && d.ID != chat.ID && Idle(d))
            ?? throw new Exception("No idle secondary device");
        f.Text = "SHEREX • Teste WASAPI em saída secundária ociosa";
        f.Refresh();
        Application.DoEvents();
        using var silence = new WasapiOut(device, AudioClientShareMode.Shared, false, 80);
        silence.Init(new SilenceProvider(WaveFormat.CreateIeeeFloatWaveFormat(48000, 2)));
        silence.Play();
        foreach (string v in new[] { "mp4", "webm" })
        {
            var rec = new Recorder(rect, s with { Video = v, Sound = device.ID }, lib);
            var job = Task.Run(rec.Run);
            for (int frame = 0; frame < 30; frame++)
            {
                f.BackColor = frame < 15 ? Color.DarkOrange : Color.Indigo;
                f.Refresh();
                Application.DoEvents();
                Thread.Sleep(45);
            }
            rec.Stop();
            var saved = job.GetAwaiter().GetResult() ?? throw new Exception("No recording");
            Console.WriteLine("PASS WASAPI " + saved.Path);
        }
        silence.Stop();
    }
}
