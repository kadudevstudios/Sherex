using System.Text.Json;
using Microsoft.VisualBasic.FileIO;
using NAudio.CoreAudioApi;

namespace Sherex;

public partial class Shell
{
    string? picked;

    public static void InstallEncoder(string source)
    {
        MediaPaths.Local(source);
        var target = Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe");
        var stage = target + "." + Guid.NewGuid().ToString("N");
        try
        {
            using (var input = File.OpenRead(source))
            using (var output = new FileStream(stage, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            {
                if (input.Length > 500_000_000) throw new InvalidDataException("FFmpeg > 500 MB");
                input.CopyTo(output);
                output.Position = 0;
                if (Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(output)) != "589E50B766D251AFDF181DD664D40BD94407E200B019989FD7468C7D118A28D0")
                    throw new InvalidDataException("SHA-256 inválido / Expected Gyan FFmpeg 9.0.2 full.");
            }
            File.Move(stage, target);
        }
        finally { File.Delete(stage); }
    }

    static string Data(Bitmap b) =>
        "data:image/png;base64," + Convert.ToBase64String(Library.Png(b));

    async Task<object?> Dispatch(string cmd, JsonElement p)
    {
        string Str(string k) => p.GetProperty(k).GetString()!;
        switch (cmd)
        {
            case "updates":
                return await CheckUpdates(p.GetProperty("automatic").GetBoolean());
            case "release":
                if (available != null) Open(available.Page);
                break;
            case "installUpdate":
                await InstallUpdate(Str("tag"));
                break;
            case "cancelUpdate":
                download?.Cancel();
                break;
            case "organize":
                await Task.Run(() => lib.Organize(Str("key"), p.GetProperty("favorite").GetBoolean(), Str("collection")));
                Changed();
                break;
            case "readRegion":
                if (busy || rec != null) throw new InvalidOperationException("SHEREX • ocupado / busy");
                busy = true;
                Hide();
                try
                {
                    await Task.Delay(200);
                    using var selector = new Selector();
                    if (selector.ShowDialog() != DialogResult.OK) return null;
                    using var region = selector.Crop();
                    Restore();
                    return await Task.Run(() => Vision.Read(region));
                }
                finally { busy = false; if (!Visible) Restore(); }
            case "encoderStatus":
                return File.Exists(Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe"));
            case "encoderSite":
                Open("https://www.gyan.dev/ffmpeg/builds/");
                break;
            case "encoderSetup":
            {
                if (busy || rec != null) throw new InvalidOperationException("SHEREX • ocupado / busy");
                using var picker = new OpenFileDialog { Filter = "FFmpeg|ffmpeg.exe" };
                if (picker.ShowDialog(this) != DialogResult.OK) return false;
                var source = picker.FileName;
                await Task.Run(() => InstallEncoder(source));
                return true;
            }
            case "review":
                await Review();
                break;
            case "init":
                List<string> savedClips;
                string? clipWarning = null;
                try
                {
                    savedClips = lib.Clips();
                }
                catch (InvalidDataException ex)
                {
                    savedClips = [];
                    clipWarning = ex.Message;
                }
                return new
                {
                    settings = s,
                    version = Updates.Current,
                    automaticChecks = Root == DefaultRoot,
                    conflicts,
                    screens = Screen.AllScreens.Select(x => new
                    {
                        w = x.Bounds.Width,
                        h = x.Bounds.Height,
                    }),
                    clips = savedClips,
                    clipWarning,
                };
            case "screens":
                return Screen.AllScreens.Select(x => new
                {
                    w = x.Bounds.Width,
                    h = x.Bounds.Height,
                });
            case "audio":
                return await Task.Run(() =>
                    new
                    {
                        mic = Recorder.Devices(DataFlow.Capture),
                        sound = Recorder.Devices(DataFlow.Render),
                    }
                );
            case "state":
                return await Task.Run(() => lib.State(s));
            case "config":
            {
                var next = p.GetProperty("settings").Deserialize<Settings>(Library.Json)!;
                if (next.Folder != s.Folder && next.Folder != picked)
                    throw new Exception("Selecione uma pasta.");
                next.Validate();
                if (next.Startup != s.Startup)
                {
                    using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Run"
                    );
                    if (next.Startup)
                        key.SetValue("SherexAlpha", "\"" + Application.ExecutablePath + "\"");
                    else
                        key.DeleteValue("SherexAlpha", false);
                }
                lib.Set("settings", next);
                s = next;
                MenuSetup();
                conflicts = Desktop.Bind(Handle, s.Keys);
                return conflicts;
            }
            case "browse":
                using (var f = new FolderBrowserDialog { InitialDirectory = s.Folder })
                    return f.ShowDialog(this) == DialogResult.OK ? picked = f.SelectedPath : null;
            case "folder":
                Directory.CreateDirectory(s.Folder);
                Open(s.Folder);
                break;
            case "website":
                Open("https://sherexapp.netlify.app/");
                break;
            case "link":
                if (s.Link.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    Open(s.Link);
                break;
            case "capture":
                await CaptureArea(Str("mode"), p.GetProperty("video").GetBoolean());
                break;
            case "pause":
                if (rec is { Ending: false })
                    rec.Pause();
                break;
            case "stop":
                rec?.Stop();
                break;
            case "cancel":
                if (
                    MessageBox.Show(
                        this,
                        "Descartar gravação? / Discard recording?",
                        "SHEREX",
                        MessageBoxButtons.YesNo
                    ) == DialogResult.Yes
                )
                    rec?.Stop(true);
                break;
            case "clips":
            {
                var clips = lib.Clips();
                if (p.TryGetProperty("index", out var index))
                    clips.RemoveAt(index.GetInt32());
                else
                {
                    var text = Clipboard.GetText();
                    if (text.Length is 0 or > 10000)
                        throw new Exception("Texto • 1–10000");
                    clips.Insert(0, text);
                    if (clips.Count > 50)
                        throw new Exception("Máximo de 50 textos / 50 items max");
                }
                lib.Set("clips", clips);
                return clips;
            }
            case "text":
                Clipboard.SetText(Str("text"));
                break;
            case "pick":
                Hide();
                try
                {
                    await Task.Delay(2500);
                    using var b = Desktop.Snap(new Rectangle(Cursor.Position, new Size(1, 1)));
                    return ColorTranslator.ToHtml(b.GetPixel(0, 0));
                }
                finally
                {
                    Restore();
                }
            case "import":
                using (
                    var dialog = new OpenFileDialog
                    {
                        Filter = "Images|*.png;*.jpg;*.jpeg;*.webp;*.bmp;*.gif",
                    }
                )
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return null;
                    var path = dialog.FileName;
                    return await Task.Run(() =>
                    {
                        using var b = Library.Load(path);
                        return new
                        {
                            src = Data(b),
                            name = Path.GetFileName(path),
                            bytes = new FileInfo(path).Length,
                        };
                    });
                }
            case "save":
            case "ocr":
            case "copyData":
            {
                var str = Str("data");
                if (!str.StartsWith("data:image/png;base64,", StringComparison.Ordinal))
                    throw new InvalidDataException("Esperado PNG em base64.");
                using var b = await Task.Run(() =>
                    Library.Decode(Convert.FromBase64String(str[(str.IndexOf(',') + 1)..]))
                );
                if (cmd == "ocr") return await Task.Run(() => Vision.Read(b));
                if (cmd == "copyData")
                {
                    Copy(b);
                    break;
                }
                var cfg = s with { Format = Str("format") };
                if (p.TryGetProperty("name", out var name))
                    cfg = cfg with { Prefix = name.GetString()! };
                var item = await Task.Run(() => lib.Save(b, cfg, "image"));
                Changed(item);
                return item;
            }
            case "thumb":
                return await Task.Run(() => lib.Get(Str("key")).Thumb);
            default:
            {
                var e = lib.Get(Str("key"));
                var path = e.Path;
                if (cmd is not ("delete" or "locate"))
                    MediaPaths.Existing(path);
                if (
                    Path.GetExtension(path)
                    is not (".png" or ".jpg" or ".webp" or ".gif" or ".mp4" or ".webm")
                )
                    throw new Exception("Formato inválido");
                switch (cmd)
                {
                    case "open":
                        if (!File.Exists(path))
                            throw new FileNotFoundException(path);
                        Open(path);
                        break;
                    case "locate":
                        Open(Path.GetDirectoryName(path)!);
                        break;
                    case "rename":
                        lib.Rename(e, Str("name"));
                        Changed();
                        break;
                    case "delete":
                        var review = FileReview.Inspect(e);
                        if (
                            MessageBox.Show(
                                this,
                                (
                                    review.Present
                                        ? "Enviar à lixeira? / Recycle?"
                                        : "Remover registro? / Forget?"
                                )
                                    + "\n"
                                    + path,
                                "SHEREX",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning,
                                MessageBoxDefaultButton.Button2
                            ) == DialogResult.Yes
                        )
                        {
                            if (review.Confirm(lib))
                                FileSystem.DeleteFile(
                                    path,
                                    UIOption.OnlyErrorDialogs,
                                    RecycleOption.SendToRecycleBin,
                                    UICancelOption.ThrowException
                                );
                            lib.Forget(e);
                            Changed();
                        }
                        break;
                    case "export":
                        using (
                            var d = new SaveFileDialog
                            {
                                FileName = Path.GetFileName(path),
                                Filter = "SHEREX|*" + Path.GetExtension(path),
                            }
                        )
                        {
                            if (d.ShowDialog(this) == DialogResult.OK)
                            {
                                var dest = d.FileName;
                                MediaPaths.Local(dest);
                                if (File.Exists(dest))
                                    throw new IOException(
                                        "Escolha um nome livre para preservar o arquivo existente."
                                    );
                                if (
                                    !Path.GetExtension(dest)
                                        .Equals(
                                            Path.GetExtension(path),
                                            StringComparison.OrdinalIgnoreCase
                                        )
                                )
                                    throw new Exception("Extensão inválida");
                                await Task.Run(() => MediaPaths.Export(path, dest));
                            }
                        }
                        break;
                    case "image":
                        return await Task.Run(() =>
                        {
                            using var b = Library.Load(path);
                            return Data(b);
                        });
                    case "copy":
                        if (e.Kind is "gif" or "video")
                            Clipboard.SetFileDropList(new() { path });
                        else
                        {
                            using var b = await Task.Run(() => Library.Load(path));
                            Copy(b);
                        }
                        break;
                    default:
                        throw new Exception("Comando inválido");
                }
                break;
            }
        }
        return null;
    }
}
