using System.Diagnostics;

namespace Sherex;

public partial class Shell
{
    readonly CancellationTokenSource lifetime = new();
    CancellationTokenSource? download;
    UpdateRelease? available;
    bool checking;
    string? announced;
    string Localize(string pt, string en) => s.Lang == "en" ? en : pt;
    bool Installed => string.Equals(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Programs", "SHEREX Preview", "Sherex.exe"), Application.ExecutablePath, StringComparison.OrdinalIgnoreCase);

    async Task<object> CheckUpdates(bool automatic)
    {
        if (checking || download != null || (automatic && (!s.AutoUpdates || Root != DefaultRoot)))
            return new { status = "skip" };
        checking = true;
        try
        {
            var next = await Updates.Check(lifetime.Token);
            if (IsDisposed || (automatic && !s.AutoUpdates)) return new { status = "skip" };
            available = next;
            if (available == null) return new { status = "current" };
            if (announced != available.Tag)
            {
                announced = available.Tag;
                Notify(Localize("Atualização disponível", "Update available") + " · " + available.Tag);
            }
            return new { status = "available", tag = available.Tag, installable = available.Hash != null && Installed, portable = !Installed };
        }
        catch (Exception)
        {
            return new { status = "offline" };
        }
        finally { checking = false; }
    }

    async Task InstallUpdate(string tag)
    {
        var release = available;
        if (!Installed || checking || download != null || release?.Hash == null || release.Tag != tag)
            throw new InvalidOperationException(Localize("Verifique atualizações novamente.", "Check for updates again."));
        if (rec != null || busy)
            throw new InvalidOperationException(Localize("Finalize a operação atual.", "Finish the current operation."));
        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
        download = cancel;
        string dir = Path.Combine(Root, "Updates");
        string file = Path.Combine(dir, Guid.NewGuid().ToString("N") + ".exe");
        bool launched = false;
        try
        {
            Directory.CreateDirectory(dir);
            var progress = new Progress<int>(percent => {
                if (!IsDisposed && download == cancel) Send(new { eventName = "download", percent });
            });
            await Updates.Fetch(release, file, progress, cancel.Token);
            using var locked = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
            await Updates.Verify(locked, release, cancel.Token);
            var info = FileVersionInfo.GetVersionInfo(file);
            if ("v" + info.FileVersion != tag || info.ProductName != "SHEREX Preview" || info.CompanyName != "KaduDev Studios")
                throw new InvalidDataException();
            if (cancel.IsCancellationRequested || IsDisposed) return;
            if (busy || rec != null || !Visible || WindowState == FormWindowState.Minimized)
            {
                Notify(Localize("Instalação adiada. Tente novamente quando estiver livre.", "Install deferred. Retry when idle."));
                return;
            }
            busy = true;
            try
            {
                if (MessageBox.Show(this, Localize(
                    $"Instalar SHEREX {tag} do GitHub e reiniciar? Salve suas edições antes de continuar. SHA-256 conferido. A assinatura digital não foi verificada.",
                    $"Install SHEREX {tag} from GitHub and restart? Save your edits first. SHA-256 matched. Digital signature was not verified."),
                    "SHEREX", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;
                using var proc = Process.Start(new ProcessStartInfo(file, "/SHEREXUPDATE")
                    { UseShellExecute = false, WorkingDirectory = dir }) ?? throw new IOException();
                launched = true;
                exiting = true;
            }
            finally { busy = false; }
            Close();
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested) { }
        catch (Exception)
        {
            throw new IOException(Localize("Falha ao baixar ou validar a atualização. Confira a conexão e tente novamente.",
                "Download or verification failed. Check your connection and retry."));
        }
        finally
        {
            download = null;
            if (!launched) DeleteUpdate(file);
        }
    }

    static void DeleteUpdate(string file)
    {
        try { File.Delete(file); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    void CleanUpdates()
    {
        var dir = Path.Combine(Root, "Updates");
        try
        {
            if (!Directory.Exists(dir) || new DirectoryInfo(dir).LinkTarget != null) return;
            foreach (var file in Directory.EnumerateFiles(dir, "*.exe"))
                if (Guid.TryParseExact(Path.GetFileNameWithoutExtension(file), "N", out _))
                    DeleteUpdate(file);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
