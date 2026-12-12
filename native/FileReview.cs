namespace Sherex;

/// Snapshot the facts shown to the user. A missing entry can only be forgotten.
public sealed record FileReview(Item Entry, bool Present, long Length, long Modified, long Created)
{
    public static FileReview Inspect(Item entry)
    {
        MediaPaths.Validate(entry);
        var file = new FileInfo(entry.Path);
        if (!file.Exists)
            return new(entry, false, 0, 0, 0);
        MediaPaths.Existing(entry.Path);
        return new(
            entry,
            true,
            file.Length,
            file.LastWriteTimeUtc.Ticks,
            file.CreationTimeUtc.Ticks
        );
    }

    public bool Confirm(Library library)
    {
        var current = library.Get(Entry.Id);
        if (current.Path != Entry.Path || Inspect(current) != this)
            throw new IOException("O arquivo mudou. Atualize o histórico e revise a seleção.");
        return Present;
    }
}
