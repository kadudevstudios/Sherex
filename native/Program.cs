namespace Sherex;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        using var mutex = new Mutex(true, @"Local\KaduDev.Sherex.Preview", out bool first);
        using var activate = new EventWaitHandle(
            false,
            EventResetMode.AutoReset,
            @"Local\KaduDev.Sherex.Preview.Open"
        );
        if (!first)
        {
            activate.Set();
            return;
        }
        try
        {
            using var shell = new Shell();
            var listener = ThreadPool.RegisterWaitForSingleObject(
                activate,
                (_, _) =>
                {
                    if (shell.IsHandleCreated && !shell.IsDisposed)
                        shell.BeginInvoke(shell.Restore);
                },
                null,
                Timeout.Infinite,
                false
            );
            try
            {
                Application.Run(shell);
            }
            finally
            {
                listener.Unregister(null);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "SHEREX", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
