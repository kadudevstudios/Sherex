namespace Sherex;

public static class MediaPaths
{
    public const long MaxPixels = 50_000_000;
    public const int MaxBytes = 128 * 1024 * 1024;

    public static void Local(string path)
    {
        if (
            string.IsNullOrWhiteSpace(path)
            || path.Length < 3
            || !char.IsAsciiLetter(path[0])
            || path[1] != ':'
            || path[2] != '\\'
            || path.AsSpan(2).Contains(':')
            || path.Contains('/')
            || path.Any(char.IsControl)
            || !string.Equals(Path.GetFullPath(path), path, StringComparison.OrdinalIgnoreCase)
            || path.Split('\\').Any(p => p.EndsWith(' ') || p.EndsWith('.'))
        )
            throw new InvalidDataException("Caminho local inválido.");
    }

    public static void Validate(Item e)
    {
        Local(e.Path);
        if (
            !Guid.TryParseExact(e.Id, "N", out _)
            || e.W < 1
            || e.H < 1
            || !(
                e.Kind switch
                {
                    "video" => Path.GetExtension(e.Path) is ".mp4" or ".webm",
                    "gif" => Path.GetExtension(e.Path) == ".gif",
                    "shot" or "image" => Path.GetExtension(e.Path) is ".jpg" or ".png" or ".webp",
                    _ => false,
                }
            )
        )
            throw new InvalidDataException("Registro de mídia inválido.");
        Library.Name(Path.GetFileNameWithoutExtension(e.Path), 120);
    }

    public static void Export(string source, string destination)
    {
        Existing(source);
        Local(destination);
        if (
            !Path.GetExtension(source)
                .Equals(Path.GetExtension(destination), StringComparison.OrdinalIgnoreCase)
        )
            throw new InvalidDataException("Extensão inválida.");
        string tmp = destination + "." + Guid.NewGuid().ToString("N") + ".partial";
        using (
            var output = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None)
        )
        {
            try
            {
                using var input = File.OpenRead(source);
                input.CopyTo(output);
                output.Flush(true);
            }
            catch
            {
                output.Dispose();
                File.Delete(tmp);
                throw;
            }
        }
        try
        {
            File.Move(tmp, destination);
        }
        finally
        {
            File.Delete(tmp);
        }
    }

    public static void Existing(string path)
    {
        Local(path);
        var f = new FileInfo(path);
        if (!f.Exists)
            throw new FileNotFoundException("Arquivo ausente.", path);
        if (f.Attributes.HasFlag(FileAttributes.ReparsePoint))
            throw new IOException(
                "O arquivo é um link ou um item virtual. Selecione uma cópia local."
            );
    }

    public static void Size(int w, int h)
    {
        if (w < 1 || h < 1 || (long)w * h > MaxPixels || w > 32767 || h > 32767)
            throw new ArgumentOutOfRangeException("Imagem fora dos limites de tamanho.");
    }
}
