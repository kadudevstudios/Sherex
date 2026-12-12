using System.IO;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Sherex;

partial class QA
{
    static void Review()
    {
        var root = Directory.CreateTempSubdirectory("SherexReview-").FullName;
        var db = new Library(root);
        var settings = new Settings
        {
            Folder = Path.Combine(root, "captures"),
            Keys = ["", "", "", "", ""],
            Fun = false,
            Tray = false,
        };
        Directory.CreateDirectory("build/review");
        foreach (bool light in new[] { false, true })
        {
            db.Set(
                "settings",
                settings with
                {
                    Theme = light ? "light" : "dark",
                    Lang = light ? "en" : "pt",
                }
            );
            using var window = new Shell(root);
            window.Size = light ? new Size(820, 590) : new Size(1220, 810);
            var web = (WebView2)window.Controls[0];
            Exception failure = null;
            window.Shown += async (_, _) =>
            {
                try
                {
                    for (int retry = 0; retry < 150; retry++)
                    {
                        await Task.Delay(100);
                        if (
                            web.CoreWebView2 != null
                            && await web.ExecuteScriptAsync("!!document.querySelector('.hero')")
                                == "true"
                        )
                            break;
                    }
                    for (int i = 0; i <= 8; i++)
                    {
                        await web.ExecuteScriptAsync(
                            $"document.querySelectorAll('aside button')[{i}].click()"
                        );
                        await Task.Delay(370);
                        var result = await web.ExecuteScriptAsync(
                            """
                            (()=>{let m=document.querySelector('main');
                            return {title:document.querySelector('h2,h1')?.innerText,overflow:m.scrollWidth-m.clientWidth,
                            unnamed:[...document.querySelectorAll('button')].filter(b=>b.offsetWidth&&!b.innerText.trim()&&!b.title&&!b.ariaLabel).length};
                            })()
                            """
                        );
                        Console.WriteLine($"{web.Width} {i} {result}");
                        using var output = File.Create($"build/review/{web.Width}-{i}.png");
                        await web.CoreWebView2.CapturePreviewAsync(
                            CoreWebView2CapturePreviewImageFormat.Png,
                            output
                        );
                    }
                    if (!light)
                    {
                        await web.ExecuteScriptAsync(
                            "document.querySelectorAll('aside button')[1].click()"
                        );
                        await Task.Delay(300);
                        await web.ExecuteScriptAsync(
                            "Array.from(document.querySelectorAll('.options button')).find(b=>b.textContent==='3s').click()"
                        );
                        await Task.Delay(200);
                        await web.ExecuteScriptAsync(
                            "document.querySelector('.sticky .primary').click()"
                        );
                        for (int i = 0; i < 25; i++)
                        {
                            await Task.Delay(70);
                            var countdown = Application
                                .OpenForms.Cast<Form>()
                                .FirstOrDefault(f => f.GetType().Name == "Countdown");
                            if (countdown != null)
                            {
                                ((Button)countdown.Controls[0]).PerformClick();
                                break;
                            }
                        }
                        await Task.Delay(700);
                        if (
                            !window.Visible
                            || db.List().Count != 0
                            || db.Read<Settings>("settings").Delay != 3
                        )
                            throw new Exception("countdown cancel");
                        Console.WriteLine("PASS delayed capture cancelled, no file");
                    }
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    window.Close();
                }
            };
            Application.Run(window);
            if (failure != null)
                throw failure;
        }
    }
}
