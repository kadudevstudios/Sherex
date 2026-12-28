using System.Diagnostics;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Sherex;

public partial class Shell : Form
{
    readonly WebView2 web = new()
    {
        Dock = DockStyle.Fill,
        DefaultBackgroundColor = Color.FromArgb(16, 16, 16),
    };
    readonly string Root;
    static readonly string DefaultRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "KaduDev",
        "Sherex-Alpha"
    );
    readonly Library lib;
    Settings s;
    string[] conflicts = [];
    readonly NotifyIcon tray = new() { Text = "SHEREX" };
    readonly System.Windows.Forms.Timer tick = new() { Interval = 350 };
    Recorder? rec;
    RecordingBar? indicator;
    bool exiting,
        busy,
        ready;
    const string Url = "https://sherex.local/index.html";

    public Shell(string? directory = null)
    {
        Root = directory ?? DefaultRoot;
        if (directory == null) CleanUpdates();
        lib = new Library(Root);
        try
        {
            s = lib.Read<Settings>("settings") ?? new();
            s.Validate(false);
        }
        catch (Exception ex)
            when (ex
                    is JsonException
                        or InvalidDataException
                        or ArgumentException
                        or FormatException
                || ex.GetType() == typeof(Exception)
            )
        {
            s = new Settings();
            MessageBox.Show(
                "Preferências inválidas. Padrões temporários ativados. O banco foi preservado.\n"
                    + ex.Message,
                "SHEREX"
            );
        }
        Text = "SHEREX Alpha";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1220, 810);
        MinimumSize = new Size(820, 590);
        Controls.Add(web);
        Shown += async (_, _) =>
        {
            try
            {
                await web.EnsureCoreWebView2Async(
                    await CoreWebView2Environment.CreateAsync(null, Path.Combine(Root, "web"))
                );
                var c = web.CoreWebView2;
                c.Settings.AreDevToolsEnabled = false;
                web.AllowExternalDrop = false;
                c.Settings.AreHostObjectsAllowed = false;
                c.PermissionRequested += (_, e) => e.State = CoreWebView2PermissionState.Deny;
                c.DownloadStarting += (_, e) => e.Cancel = true;
                c.NavigationCompleted += (_, e) =>
                {
                    if (
                        !e.IsSuccess
                        && e.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled
                    )
                        MessageBox.Show(
                            "Falha ao carregar a interface local. Reinstale o pacote completo.",
                            "SHEREX"
                        );
                };
                c.Settings.AreDefaultContextMenusEnabled = false;
                c.Settings.AreDefaultScriptDialogsEnabled = false;
                c.Settings.AreBrowserAcceleratorKeysEnabled = false;
                c.SetVirtualHostNameToFolderMapping(
                    "sherex.local",
                    Path.Combine(AppContext.BaseDirectory, "ui"),
                    CoreWebView2HostResourceAccessKind.Deny
                );
                c.NavigationStarting += (_, e) => e.Cancel = e.Uri != Url;
                c.NewWindowRequested += (_, e) => e.Handled = true;
                c.WebMessageReceived += (_, e) =>
                {
                    if (e.Source == Url && c.Source == Url && !IsDisposed)
                    {
                        var msg = e.WebMessageAsJson;
                        BeginInvoke(() => Receive(msg));
                    }
                };
                conflicts = Desktop.Bind(Handle, s.Keys);
                c.Navigate(Url);
                MenuSetup();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SHEREX");
                exiting = true;
                Close();
            }
        };
        Resize += (_, _) =>
        {
            if (WindowState == FormWindowState.Minimized && s.Minimize)
                Hide();
        };
        FormClosing += (_, e) =>
        {
            if (rec != null || busy)
            {
                e.Cancel = true;
                Restore();
                MessageBox.Show(
                    this,
                    s.Lang == "en"
                        ? "Finish the current operation before exiting."
                        : "Finalize a operação antes de sair.",
                    "SHEREX"
                );
            }
            else if (!exiting && s.Tray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        };
        FormClosed += (_, _) =>
        {
            lifetime.Cancel();
            lifetime.Dispose();
            tray.Dispose();
            tick.Dispose();
            Desktop.Bind(Handle, []);
        };
        tick.Tick += (_, _) =>
        {
            if (rec != null)
            {
                indicator?.Display(rec);
                tray.Text = Text =
                    "SHEREX  •  "
                    + (
                        rec.Ending ? "…"
                        : rec.Paused ? "II"
                        : rec.Clock.IsRunning ? "REC"
                        : "…"
                    )
                    + "  "
                    + rec.Clock.Elapsed.ToString(@"hh\:mm\:ss");
                Send(
                    new
                    {
                        eventName = "clock",
                        seconds = rec.Clock.Elapsed.TotalSeconds,
                        paused = rec.Paused,
                        gpu = rec.UsingGpu,
                        ending = rec.Ending,
                    }
                );
            }
        };
    }

    void MenuSetup()
    {
        var menu = new ContextMenuStrip();
        bool en = s.Lang == "en";
        void Add(string label, Action action) => menu.Items.Add(label, null, (_, _) => action());
        Add(en ? "Open SHEREX" : "Abrir SHEREX", Restore);
        Add(en ? "Region" : "Região", () => ActionKey(0));
        Add(en ? "All screens" : "Tela inteira", () => ActionKey(1));
        Add(en ? "Record / Stop" : "Gravar / Parar", () => ActionKey(3));
        Add(en ? "Settings" : "Configurações", () => Navigate(7));
        Add(en ? "Exit" : "Sair", () =>
        {
            exiting = true;
            Close();
            exiting = false;
        });
        tray.ContextMenuStrip?.Dispose();
        tray.ContextMenuStrip = menu;
        if (!tray.Visible)
        {
            tray.Icon = Icon;
            tray.Visible = true;
            tray.DoubleClick += (_, _) => Restore();
        }
    }

    internal void Restore()
    {
        Show();
        if (WindowState == FormWindowState.Minimized)
            WindowState = FormWindowState.Normal;
        Activate();
    }

    void Navigate(int page)
    {
        Restore();
        Send(new { eventName = "page", page });
    }

    void Send(object data)
    {
        if (ready && !IsDisposed && !web.IsDisposed && web.CoreWebView2?.Source == Url)
            web.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(data, Library.Json));
    }

    void Notify(string message)
    {
        Send(new { eventName = "toast", message });
        if (!Visible || WindowState == FormWindowState.Minimized)
            tray.ShowBalloonTip(3500, "SHEREX", message, ToolTipIcon.Info);
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == 0x312)
        {
            int i = m.WParam.ToInt32() - 100;
            BeginInvoke(() => ActionKey(i));
        }
    }

    async void ActionKey(int i)
    {
        try
        {
            if (i == 4)
                Navigate(1);
            else if (i == 3 && rec != null)
                rec.Stop();
            else if (i >= 0 && i <= 3)
                await CaptureArea(new[] { "region", "all", "active", "all" }[i], i == 3);
        }
        catch (Exception e)
        {
            Notify(e.Message);
        }
    }

    static void Open(string p)
    {
        if (!p.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            MediaPaths.Local(p);
            if (!Directory.Exists(p))
                MediaPaths.Existing(p);
        }
        Process.Start(new ProcessStartInfo(p) { UseShellExecute = true });
    }

    public static void Copy(Bitmap b) => Clipboard.SetDataObject(b, true, 5, 100);

    void Changed(Item? entry = null) => Send(new { eventName = "changed", entry });

    async Task CaptureArea(string mode, bool video)
    {
        if (rec != null || busy)
            throw new Exception("SHEREX • ocupado / busy");
        bool visible = Visible && WindowState != FormWindowState.Minimized;
        var cfg = s;
        var monitor = mode is "all" or "active" or "region" or "scroll"
            ? null
            : Screen.AllScreens.ElementAtOrDefault(int.Parse(mode))?.DeviceName
                ?? throw new InvalidOperationException("Monitor indisponível. Atualize a lista.");
        busy = true;
        try
        {
            Hide();
            if (cfg.Delay > 0)
            {
                using var countdown = new Countdown();
                if (!await countdown.Wait(cfg.Delay, cfg.Lang == "en"))
                    return;
            }
            await Task.Delay(320);
            using var selector = mode == "region" && !video ? new Selector() : null;
            var area =
                selector != null
                    ? (selector.ShowDialog() == DialogResult.OK ? selector.Area : Rectangle.Empty)
                    : mode switch
                    {
                        "all" => SystemInformation.VirtualScreen,
                        "region" or "scroll" => Desktop.Select(),
                        "active" => Desktop.Active(),
                        _ => Screen.AllScreens.FirstOrDefault(m => m.DeviceName == monitor)?.Bounds
                            ?? throw new InvalidOperationException("Monitor desconectado."),
                    };
            if (area.IsEmpty)
                return;
            if (video)
            {
                if (area.Width < 2 || area.Height < 2)
                    throw new Exception("Região inválida");
                var next = new Recorder(area, cfg, lib);
                indicator = new RecordingBar(next, () => Navigate(2));
                indicator.Show();
                rec = next;
                tick.Start();
                Send(new { eventName = "page", page = 2 });

                _ = Record(rec);
                Notify(cfg.Fun ? "VOU DESCOBRIR." : "REC");
                WindowState = FormWindowState.Minimized;
                return;
            }
            await Task.Delay(140);
            using var b =
                selector != null ? selector.Crop()
                : mode == "scroll" ? await Task.Run(() => Desktop.Scroll(area))
                : await Task.Run(() => Desktop.Snap(area));
            var item = await Task.Run(() => lib.Save(b, cfg));
            Changed(item);
            if (cfg.After == "copy")
                Copy(b);
            if (cfg.After == "folder")
                Open(cfg.Folder);
            if (cfg.After == "edit")
            {
                Restore();
                Send(new { eventName = "edit", entry = item });
            }
            Notify(cfg.Fun ? "MAIS UM PRA COLEÇÃO." : Path.GetFileName(item.Path));
        }
        finally
        {
            busy = false;
            if (visible && rec == null)
                Restore();
        }
    }

    async Task Record(Recorder job)
    {
        try
        {
            var e = await Task.Run(job.Run);
            if (e != null)
            {
                Changed(e);
                Notify($"{Path.GetFileName(e.Path)} • {e.Bytes / 1048576d:F2} MB");
            }
        }
        catch (Exception ex)
        {
            Notify(ex.Message);
        }
        finally
        {
            indicator?.Dispose();
            indicator = null;
            tick.Stop();
            rec = null;
            tray.Text = Text = "SHEREX Alpha";
            Send(new { eventName = "idle" });
            Restore();
        }
    }

    async void Receive(string msg)
    {
        int id = 0;
        try
        {
            using var json = JsonDocument.Parse(msg, new JsonDocumentOptions { MaxDepth = 12 });
            var p = json.RootElement;
            id = p.GetProperty("id").GetInt32();
            if (msg.Length > 180_000_000)
                throw new InvalidDataException("Imagem grande demais para o editor.");
            ready = true;
            var result = await Dispatch(p.GetProperty("cmd").GetString()!, p);
            Send(new { id, result });
        }
        catch (Exception ex)
        {
            Send(new { id, error = ex.Message });
        }
    }
}
