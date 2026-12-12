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
    public bool Fun { get; init; } = true;
    public bool Tray { get; init; } = true;
    public bool Minimize { get; init; }
    public bool Startup { get; init; }
    public string Folder { get; init; } =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "KaduDev",
            "Sherex",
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

    public void Validate()
    {
        if (
            !Path.IsPathFullyQualified(Folder)
            || !Regex.IsMatch(Folder, @"^[A-Za-z]:\\")
            || (
                !Directory.Exists(Folder)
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
            && (!Uri.TryCreate(Link, UriKind.Absolute, out var u) || u.Scheme != "https")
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
    string Thumb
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
        }.ToString();
        Run(
            "CREATE TABLE IF NOT EXISTS items(id TEXT PRIMARY KEY,data TEXT);CREATE TABLE IF NOT EXISTS prefs(id TEXT PRIMARY KEY,data TEXT);CREATE TABLE IF NOT EXISTS usage(day TEXT PRIMARY KEY,size INTEGER)"
        );
    }

    SqliteConnection Open()
    {
        var db = new SqliteConnection(connection);
        db.Open();
        return db;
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

    public Item Get(string id) => Read<Item>(id, true) ?? throw new Exception("Registro ausente");

    public static string Name(string s)
    {
        if (
            !Regex.IsMatch(s, @"^[\p{L}\p{N}_-][\p{L}\p{N}_ -]{0,79}$")
            || Regex.IsMatch(s, @"^(CON|PRN|AUX|NUL|COM\d|LPT\d)$", RegexOptions.IgnoreCase)
            || s.Trim() != s
        )
            throw new Exception("Nome inválido");
        return s;
    }

    public static string Target(Settings s, string ext)
    {
        s.Validate();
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
        using var sk = SKBitmap.Decode(bytes) ?? throw new Exception("Imagem inválida");
        using var data = sk.Encode(SKEncodedImageFormat.Png, 100);
        using var m = data.AsStream();
        using var b = new Bitmap(m);
        return new Bitmap(b);
    }

    public static Bitmap Load(string path) => Decode(File.ReadAllBytes(path));

    public Item Save(Bitmap b, Settings s, string kind = "shot")
    {
        string path = Target(s, s.Format);
        var bytes = Png(b);
        if (s.Format != "png")
        {
            using var sk = SKBitmap.Decode(bytes);
            using var encoded = sk.Encode(
                s.Format == "jpg" ? SKEncodedImageFormat.Jpeg : SKEncodedImageFormat.Webp,
                s.Quality
            ) ?? throw new Exception("Encoder indisponível");
            bytes = encoded.ToArray();
        }
        using (var f = new FileStream(path, FileMode.CreateNew))
            f.Write(bytes);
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

    public void Rename(Item e, string name)
    {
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

    public List<Item> List()
    {
        using var db = Open();
        using var q = db.CreateCommand();
        q.CommandText =
            "SELECT json_set(data,'$.thumb','') FROM items ORDER BY json_extract(data,'$.time') DESC";
        using var r = q.ExecuteReader();
        var result = new List<Item>();
        while (r.Read())
        {
            var e = JsonSerializer.Deserialize<Item>(r.GetString(0), Json)!;
            var f = new FileInfo(e.Path);
            result.Add(e with { Bytes = f.Exists ? f.Length : -1 });
        }
        return result;
    }

    public object State(Settings s)
    {
        var items = List();
        var paths = items.Select(i => i.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        long other = 0;
        int count = 0;
        string? warning = null;
        try
        {
            if (Directory.Exists(s.Folder))
                foreach (var p in Directory.EnumerateFiles(s.Folder))
                    if (!paths.Contains(p))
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
            "INSERT OR REPLACE INTO usage VALUES($0,$1)",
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
