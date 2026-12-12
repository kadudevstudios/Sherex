using System.Diagnostics;
using System.IO;
using Sherex;

partial class QA
{
    static void Interrupt()
    {
        var scratch = Directory.CreateTempSubdirectory("Sherex-CrashQA-").FullName;
        var info = new ProcessStartInfo(Environment.ProcessPath!)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
        };
        info.ArgumentList.Add("45");
        info.Environment["TEMP"] = scratch;
        info.Environment["TMP"] = scratch;
        using var worker = Process.Start(info)!;
        string marker = null;
        if (
            !SpinWait.SpinUntil(
                () =>
                {
                    marker = Directory
                        .EnumerateFiles(scratch, "frames.mp4", SearchOption.AllDirectories)
                        .FirstOrDefault();
                    return marker != null || worker.HasExited;
                },
                20000
            ) || worker.HasExited
        )
            throw new Exception("No encoder reached");
        Thread.Sleep(600);
        worker.Kill();
        worker.WaitForExit();
        var root = Directory.GetDirectories(scratch, "SherexQA-*").Single();
        var lib = new Library(root);
        Thread.Sleep(1500);
        var count = lib.List().Count;
        var finals = Directory.GetFiles(Path.Combine(root, "captures")).Length;
        Console.WriteLine(
            $"records={count} final_files={finals} temp_residue={File.Exists(marker)}"
        );
        if (count != 0 || finals != 0)
            throw new Exception("Partial file published");
        Console.WriteLine("PASS forced QA host closure");
        if (File.Exists(marker))
            File.Delete(marker);
    }
}
