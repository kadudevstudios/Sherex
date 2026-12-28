using System.Drawing.Imaging;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using SkiaSharp;

namespace Sherex;

public record Settings
{
    public string Lang { get; init; } = "pt";
    public string Theme { get; init; } = "dark";
    public string Accent { get; init; } = "ember";
    public string Encoder { get; init; } = "cpu";
    public bool Motion { get; init; } = true;
    public bool Fun { get; init; } = true;
    public bool Tray { get; init; } = true;
    public bool Minimize { get; init; }
    public bool Startup { get; init; }
    public bool AutoUpdates { get; init; } = true;
    public string Folder { get; init; } =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "KaduDev",
            "Sherex-Alpha",
            "Captures"
        );
    public string Prefix { get; init; } = "Sherex";
    public string Format { get; init; } = "png";
    public int Quality { get; init; } = 92;
    public int Delay { get; init; }
    public string After { get; init; } = "save";
    public string Video { get; init; } = "mp4";
    public int Fps { get; init; } = 30;
    public int Width { get; init; }
    public int Rate { get; init; } = 6000;
    public string Mic { get; init; } = "";
    public string Sound { get; init; } = "";
    public double Limit { get; init; } = 28;
    public int Days { get; init; }
    public string[] Keys { get; init; } =
    ["PrintScreen", "Control+PrintScreen", "Alt+PrintScreen", "Control+Shift+R", "Control+Shift+S"];
    public string Link { get; init; } = "";

    public void Validate(bool requireFolder = true)
    {
        MediaPaths.Local(Folder);
        if (
            Lang is not ("pt" or "en")
            || Accent is not ("ember" or "mint" or "iris")
            || Encoder is not ("cpu" or "nvenc")
            || Theme is not ("dark" or "light")
            || After is not ("save" or "copy" or "edit" or "folder")
            || Keys == null
            || Keys.Any(k => k == null || k.Length > 64)
            || Mic == null
            || Sound == null
            || Link == null
            || !double.IsFinite(Limit)
        )
            throw new InvalidDataException("Preferências inválidas.");
        if (
            !Path.IsPathFullyQualified(Folder)
            || !Regex.IsMatch(Folder, @"^[A-Za-z]:\\")
            || (
                requireFolder
                && !Directory.Exists(Folder)
                && !Directory.Exists(Path.GetDirectoryName(Folder) ?? Folder)
            )
        )
            throw new Exception("Diretório inválido");
        Library.Name(Prefix);
        if (
            Format is not ("png" or "jpg" or "webp")
            || Video is not ("mp4" or "webm" or "gif")
            || Fps is not (15 or 24 or 30 or 60)
            || Width is not (0 or 1280 or 1920 or 2560)
            || Rate is < 100 or > 100000
            || Delay is < 0 or > 3600
            || Quality is < 1 or > 100
            || Days is < 0 or > 36500
            || Limit <= 0
            || Keys.Length != 5
        )
            throw new Exception("Configuração inválida");
        if (
            Link != ""
            && (
                !Uri.TryCreate(Link, UriKind.Absolute, out var u)
                || u.Scheme != "https"
                || u.UserInfo != ""
                || string.IsNullOrWhiteSpace(u.Host)
            )
        )
            throw new Exception("HTTPS obrigatório");
    }
}

public record Item(
    string Id,
    string Path,
    string Kind,
    int W,
    int H,
    long Time,
    long Bytes,
    double Seconds,
    string Thumb,
    bool Favorite = false,
    string Collection = ""
);

public class Library
{
    readonly string connection;
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public Library(string root)
    {
        Directory.CreateDirectory(root);
        connection = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(root, "library.db"),
            DefaultTimeout = 4,
        }.ToString();
        Run(
            "CREATE TABLE IF NOT EXISTS items(id TEXT PRIMARY KEY,data TEXT);CREATE TABLE IF NOT EXISTS prefs(id TEXT PRIMARY KEY,data TEXT);CREATE TABLE IF NOT EXISTS usage(day TEXT PRIMARY KEY,size INTEGER);"
        );
        // Keep 0.9.0 records intact. The projection never embeds thumbnails and is updated in the same transaction.
        Run(
            """
            BEGIN IMMEDIATE;
            CREATE TABLE IF NOT EXISTS listing(id TEXT PRIMARY KEY,created INTEGER,data TEXT NOT NULL);
            CREATE INDEX IF NOT EXISTS byCreated ON listing(created DESC);
            CREATE TRIGGER IF NOT EXISTS listInsert AFTER INSERT ON items BEGIN
            INSERT OR REPLACE INTO listing VALUES(NEW.id,json_extract(NEW.data,'$.time'),json_set(NEW.data,'$.thumb','')); END;
            CREATE TRIGGER IF NOT EXISTS listUpdate AFTER UPDATE ON items BEGIN
            DELETE FROM listing WHERE id=OLD.id;
            INSERT OR REPLACE INTO listing VALUES(NEW.id,json_extract(NEW.data,'$.time'),json_set(NEW.data,'$.thumb','')); END;
            CREATE TRIGGER IF NOT EXISTS listDelete AFTER DELETE ON items BEGIN DELETE FROM listing WHERE id=OLD.id; END;
            INSERT OR IGNORE INTO listing SELECT id,json_extract(data,'$.time'),json_set(data,'$.thumb','') FROM items WHERE NOT EXISTS (SELECT 1 FROM listing WHERE listing.id=items.id) AND json_valid(data);
            COMMIT;
            """
        );
    }

    SqliteConnection Open()
    {
        var db = new SqliteConnection(connection);
        try
        {
            db.Open();
            return db;
        }
        catch
        {
            db.Dispose();
            throw;
        }
    }

    void Run(string sql, params object[] args)
    {
        using var db = Open();
        using var q = db.CreateCommand();
        q.CommandText = sql;
        for (int i = 0; i < args.Length; i++)
            q.Parameters.AddWithValue("$" + i, args[i]);
        q.ExecuteNonQuery();
    }

    public T? Read<T>(string key, bool item = false)
    {
        using var db = Open();
        using var q = db.CreateCommand();
        q.CommandText = item
            ? "SELECT data FROM items WHERE id=$id"
            : "SELECT data FROM prefs WHERE id=$id";
        q.Parameters.AddWithValue("$id", key);
        return q.ExecuteScalar() is string s ? JsonSerializer.Deserialize<T>(s, Json) : default;
    }

    public void Set(string key, object value) =>
        Run(
            "INSERT OR REPLACE INTO prefs VALUES($0,$1)",
            key,
            JsonSerializer.Serialize(value, Json)
        );

    public List<string> Clips()
    {
        try
        {
            var values = Read<List<string>>("clips") ?? [];
            if (values.Count > 50 || values.Any(v => v == null || v.Length > 10000))
                throw new InvalidDataException("Textos inválidos.");
            return values;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Textos da área de transferência inválidos.", ex);
        }
    }

    public Item Get(string id)
    {
        var item = Read<Item>(id, true) ?? throw new Exception("Registro ausente");
        if (item.Id != id)
            throw new InvalidDataException("ID inválido");
        MediaPaths.Validate(item);
        return item;
    }

    public static string Name(string s, int max = 80)
    {
        if (
            string.IsNullOrEmpty(s)
            || s.Length > max
            || !Regex.IsMatch(s, @"^[\p{L}\p{N}_-][\p{L}\p{N}_ -]{0,119}$")
            || Regex.IsMatch(
                s,
                @"^(CON|PRN|AUX|NUL|COM[0-9¹²³]|LPT[0-9¹²³])$",
                RegexOptions.IgnoreCase
            )
            || s.Trim() != s
        )
            throw new Exception("Nome inválido");
        return s;
    }

    public static string Target(Settings s, string ext)
    {
        s.Validate();
        if (ext is not ("jpg" or "webp" or "png" or "mp4" or "webm" or "gif"))
            throw new InvalidDataException("Extensão inválida");
        Directory.CreateDirectory(s.Folder);
        return Path.Combine(
            s.Folder,
            $"{Name(s.Prefix)}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid().ToString("N")[..5]}.{ext}"
        );
    }

    public static byte[] Png(Bitmap b)
    {
        using var m = new MemoryStream();
        b.Save(m, ImageFormat.Png);
        return m.ToArray();
    }

    public static Bitmap Decode(byte[] bytes)
    {
        if (bytes.Length > MediaPaths.MaxBytes)
            throw new InvalidDataException("Imagem maior que 128 MiB.");
        using var source = new MemoryStream(bytes, false);
        using var codec = SKCodec.Create(source)
            ?? throw new InvalidDataException("Imagem inválida");
        MediaPaths.Size(codec.Info.Width, codec.Info.Height);
        using var sk = SKBitmap.Decode(codec) ?? throw new Exception("Imagem inválida");
        using var data = sk.Encode(SKEncodedImageFormat.Png, 100);
        using var m = data.AsStream();
        using var b = new Bitmap(m);
        return new Bitmap(b);
    }

    public static Bitmap Load(string path)
    {
        MediaPaths.Existing(path);
        using var file = File.OpenRead(path);
        if (file.Length > MediaPaths.MaxBytes)
            throw new InvalidDataException("Imagem maior que 128 MiB.");
        var bytes = new byte[(int)file.Length];
        file.ReadExactly(bytes);
        return Decode(bytes);
    }

    public Item Save(Bitmap b, Settings s, string kind = "shot")
    {
        string path = Target(s, s.Format);
        MediaPaths.Size(b.Width, b.Height);
        string tmp = path + ".partial";
        using (var f = new FileStream(tmp, FileMode.CreateNew))
        {
            try
            {
                if (s.Format == "png")
                    b.Save(f, ImageFormat.Png);
                else
                {
                    var bits = b.LockBits(
                        new Rectangle(Point.Empty, b.Size),
                        ImageLockMode.ReadOnly,
                        PixelFormat.Format32bppPArgb
                    );
                    try
                    {
                        using var sk = new SKBitmap();
                        if (
                            !sk.InstallPixels(
                                new SKImageInfo(
                                    b.Width,
                                    b.Height,
                                    SKColorType.Bgra8888,
                                    SKAlphaType.Premul
                                ),
                                bits.Scan0,
                                bits.Stride
                            )
                        )
                            throw new IOException("Falha ao acessar pixels");
                        using var encoded = sk.Encode(
                            s.Format == "jpg"
                                ? SKEncodedImageFormat.Jpeg
                                : SKEncodedImageFormat.Webp,
                            s.Quality
                        ) ?? throw new IOException("Encoder indisponível");
                        encoded.SaveTo(f);
                    }
                    finally
                    {
                        b.UnlockBits(bits);
                    }
                }
                f.Flush(true);
            }
            catch
            {
                f.Close();
                File.Delete(tmp);
                throw;
            }
        }
        try
        {
            File.Move(tmp, path);
        }
        finally
        {
            File.Delete(tmp);
        }
        return Add(path, b, kind, 0);
    }

    public Item Add(string path, Bitmap b, string kind, double seconds)
    {
        var ratio = Math.Min(1, Math.Min(360d / b.Width, 240d / b.Height));
        using var thumb = new Bitmap(
            b,
            new Size(Math.Max(1, (int)(b.Width * ratio)), Math.Max(1, (int)(b.Height * ratio)))
        );
        using var stream = new MemoryStream();
        thumb.Save(stream, ImageFormat.Jpeg);
        var entry = new Item(
            Guid.NewGuid().ToString("N"),
            path,
            kind,
            b.Width,
            b.Height,
            DateTimeOffset.Now.ToUnixTimeMilliseconds(),
            new FileInfo(path).Length,
            seconds,
            Convert.ToBase64String(stream.ToArray())
        );
        Put(entry);
        return entry;
    }

    void Put(Item e) =>
        Run("INSERT OR REPLACE INTO items VALUES($0,$1)", e.Id, JsonSerializer.Serialize(e, Json));

    public void Organize(string id, bool favorite, string collection)
    {
        collection = collection.Trim();
        if (collection.Length > 48 || collection.Any(char.IsControl))
            throw new InvalidDataException("Coleção inválida / Invalid collection");
        Get(id);
        Run("UPDATE items SET data=json_set(data,'$.favorite',json($0),'$.collection',$1) WHERE id=$2",
            favorite ? "true" : "false", collection, id);
    }

    public void Rename(Item e, string name)
    {
        MediaPaths.Existing(e.Path);
        var p = Path.Combine(
            Path.GetDirectoryName(e.Path)!,
            Name(name) + Path.GetExtension(e.Path)
        );
        File.Move(e.Path, p);
        try
        {
            Put(e with { Path = p });
        }
        catch
        {
            File.Move(p, e.Path);
            throw;
        }
    }

    public void Forget(Item e) => Run("DELETE FROM items WHERE id=$0", e.Id);

    public List<Item> List(Action? invalid = null)
    {
        using var db = Open();
        using var q = db.CreateCommand();
        q.CommandText = "SELECT data,id FROM listing ORDER BY created DESC";
        using var r = q.ExecuteReader();
        var result = new List<Item>();
        while (r.Read())
        {
            Item e;
            try
            {
                e = JsonSerializer.Deserialize<Item>(r.GetString(0), Json)
                    ?? throw new InvalidDataException();
                if (e.Id != r.GetString(1))
                    throw new InvalidDataException("ID inconsistente.");
                MediaPaths.Validate(e);
            }
            catch (Exception ex)
                when (ex is JsonException or InvalidDataException or ArgumentException
                    || ex.GetType() == typeof(Exception)
                )
            {
                if (invalid == null)
                    throw;
                invalid();
                continue;
            }
            result.Add(e);
        }
        r.Close();
        // One directory traversal per large group instead of one filesystem lookup per item.
        foreach (
            var group in Enumerable
                .Range(0, result.Count)
                .GroupBy(
                    i => Path.GetDirectoryName(result[i].Path)!,
                    StringComparer.OrdinalIgnoreCase
                )
        )
        {
            var indexes = group.ToArray();
            Dictionary<string, long>? sizes = null;
            if (indexes.Length >= 32)
            {
                try
                {
                    sizes = new(StringComparer.OrdinalIgnoreCase);
                    foreach (var file in new DirectoryInfo(group.Key).EnumerateFiles())
                    {
                        if (sizes.Count > indexes.Length * 4)
                        {
                            sizes = null;
                            break;
                        }
                        sizes[file.FullName] = file.Length;
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    sizes = null;
                }
            }
            foreach (var i in indexes)
            {
                var item = result[i];
                long length;
                if (sizes != null)
                    length = sizes.GetValueOrDefault(item.Path, -1L);
                else
                {
                    var f = new FileInfo(item.Path);
                    length = f.Exists ? f.Length : -1;
                }
                result[i] = item with { Bytes = length };
            }
        }
        return result;
    }

    public object State(Settings s)
    {
        int corrupt = 0;
        var items = List(() => corrupt++);
        var paths = items.Select(i => i.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        long other = 0;
        int count = 0;
        string? warning = corrupt == 0 ? null : $"{corrupt} registro(s) inválido(s) ignorado(s).";
        try
        {
            if (Directory.Exists(s.Folder))
                foreach (var p in Directory.EnumerateFiles(s.Folder))
                    if (
                        !paths.Contains(p)
                        && !p.EndsWith(".partial", StringComparison.OrdinalIgnoreCase)
                    )
                    {
                        other += new FileInfo(p).Length;
                        count++;
                    }
        }
        catch (Exception ex)
        {
            warning = ex.Message;
        }
        Run(
            "INSERT INTO usage VALUES($0,$1) ON CONFLICT(day) DO UPDATE SET size=excluded.size WHERE size!=excluded.size",
            DateTime.Now.ToString("yyyy-MM-dd"),
            items.Sum(e => Math.Max(e.Bytes, 0)) + other
        );
        using var db = Open();
        using var q = db.CreateCommand();
        q.CommandText = "SELECT day,size FROM usage ORDER BY day DESC LIMIT 30";
        using var r = q.ExecuteReader();
        var days = new List<object>();
        while (r.Read())
            days.Add(new { day = r.GetString(0), size = r.GetInt64(1) });
        days.Reverse();
        return new
        {
            items,
            other,
            count,
            days,
            warning,
        };
    }
}
