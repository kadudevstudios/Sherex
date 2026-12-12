using Microsoft.VisualBasic.FileIO;

namespace Sherex;

public partial class Shell
{
    async Task Review()
    {
        if (s.Days < 1)
            return;
        var threshold = DateTimeOffset.Now.AddDays(-s.Days).ToUnixTimeMilliseconds();
        var files = await Task.Run(() =>
            lib.List()
                .Where(e => e.Time < threshold && e.Bytes >= 0)
                .Select(FileReview.Inspect)
                .Where(r => r.Present)
                .ToArray()
        );
        bool en = s.Lang == "en";
        using var form = new Form
        {
            Text = en ? "Review files" : "Revisar arquivos",
            StartPosition = FormStartPosition.CenterParent,
            Size = new Size(750, 450),
            MinimumSize = new Size(480, 320),
            Icon = Icon,
        };
        var list = new CheckedListBox
        {
            Dock = DockStyle.Fill,
            HorizontalScrollbar = true,
            CheckOnClick = true,
        };
        foreach (var review in files)
            list.Items.Add(
                $"{DateTimeOffset.FromUnixTimeMilliseconds(review.Entry.Time):d}   {review.Length / 1048576d:F2} MB    {review.Entry.Path}"
            );
        var button = new Button
        {
            Dock = DockStyle.Bottom,
            Height = 46,
            Text = en ? "Recycle selected files" : "Enviar arquivos marcados à lixeira",
            DialogResult = DialogResult.OK,
            Enabled = false,
        };
        list.ItemCheck += (_, e) =>
            button.Enabled =
                list.CheckedItems.Count + (e.NewValue == CheckState.Checked ? 1 : -1) > 0;
        form.Controls.Add(list);
        form.Controls.Add(button);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        var selected = list.CheckedIndices.Cast<int>().Select(i => files[i]).ToList();
        if (
            MessageBox.Show(
                this,
                (en ? "Recycle selected files?" : "Enviar arquivos marcados à lixeira?")
                    + " ("
                    + selected.Count
                    + ")",
                "SHEREX",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            ) != DialogResult.Yes
        )
            return;
        try
        {
            await Task.Run(() =>
            {
                foreach (var review in selected)
                {
                    if (!review.Confirm(lib))
                        continue;
                    var e = review.Entry;
                    FileSystem.DeleteFile(
                        e.Path,
                        UIOption.OnlyErrorDialogs,
                        RecycleOption.SendToRecycleBin,
                        UICancelOption.ThrowException
                    );
                    lib.Forget(e);
                }
            });
        }
        finally
        {
            Changed();
        }
    }
}
