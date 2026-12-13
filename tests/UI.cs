using System.IO;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Sherex;

static class UI
{
    public static void Run(string root)
    {
        var db = new Library(root);
        db.Set(
            "settings",
            new Settings
            {
                Folder = Path.Combine(root, "shots"),
                Fun = false,
                Tray = false,
            }
        );
        using var shell = new Shell(root);
        var web = (WebView2)shell.Controls[0];
        Exception fault = null;
        shell.Shown += async (_, _) =>
        {
            try
            {
                async Task Eval(string js, string label)
                {
                    for (int i = 0; i < 60; i++)
                    {
                        await Task.Delay(100);
                        if (web.CoreWebView2 != null && await web.ExecuteScriptAsync(js) == "true")
                        {
                            Console.WriteLine("PASS " + label);
                            return;
                        }
                    }
                    throw new Exception(
                        label
                            + " "
                            + await web.ExecuteScriptAsync("document.body.innerText.slice(0,500)")
                    );
                }
                await Eval("!!document.querySelector('.hero')", "WebView dashboard");
                await Eval("document.querySelector('.item img')?.naturalWidth>0", "lazy thumbnail");
                using (var stream = File.Create("build/overview.png"))
                    await web.CoreWebView2.CapturePreviewAsync(
                        CoreWebView2CapturePreviewImageFormat.Png,
                        stream
                    );
                for (int i = 1; i <= 8; i++)
                {
                    await web.ExecuteScriptAsync(
                        $"document.querySelectorAll('aside button')[{i}].click()"
                    );
                    await Eval(
                        $"document.querySelector('h2')?.textContent===document.querySelectorAll('aside button')[{i}].firstChild.nextSibling.textContent",
                        "page " + i
                    );
                }
                await web.ExecuteScriptAsync(
                    "document.querySelectorAll('aside button')[3].click()"
                );
                await Task.Delay(200);
                await web.ExecuteScriptAsync(
                    "Array.from(document.querySelectorAll('.item')).find(b=>b.title.endsWith('.jpg')).click()"
                );
                await Eval("!!document.querySelector('.modal')", "history preview");
                await web.ExecuteScriptAsync(
                    "Array.from(document.querySelectorAll('.modal button')).find(b=>b.textContent.includes('Editar')).click()"
                );
                await Eval("document.querySelector('canvas')?.width===320", "editor");
                await web.ExecuteScriptAsync(
                    """
                    window.setInput=(input,value)=>{
                      Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,'value').set.call(input,value);
                      input.dispatchEvent(new Event("input",{bubbles:true}));
                    };
                    setInput(document.querySelector('.editor input[type=number]'),'160');
                    """
                );
                await Task.Delay(180);
                await web.ExecuteScriptAsync(
                    "Array.from(document.querySelectorAll('.editor button')).find(b=>b.textContent.includes('Redimensionar')).click()"
                );
                await Eval("document.querySelector('canvas').width===160", "resize");
                await web.ExecuteScriptAsync("document.querySelector('[title=Undo]').click()");
                await Eval("document.querySelector('canvas').width===320", "undo");
                await web.ExecuteScriptAsync("document.querySelector('[title=Redo]').click()");
                await Eval("document.querySelector('canvas').width===160", "redo");
                int before = db.List().Count;
                await web.ExecuteScriptAsync("document.querySelector('.editor .primary').click()");
                await Task.Delay(900);
                if (db.List().Count != before + 1)
                    throw new Exception("editor save");
                Console.WriteLine("PASS editor save");
                if (db.List().First().W != 160)
                    throw new Exception("saved dimensions");
                await web.ExecuteScriptAsync(
                    "document.querySelectorAll('aside button')[6].click()"
                );
                await Eval("!!document.querySelector('.tools input')", "tools");
                await web.ExecuteScriptAsync(
                    "setInput(document.querySelector('.tools input'),'SHEREX')"
                );
                await Task.Delay(180);
                await web.ExecuteScriptAsync(
                    "Array.from(document.querySelectorAll('.tools button')).find(b=>b.textContent.includes('Gerar')).click()"
                );
                await Eval(
                    "document.querySelector('.tools img')?.naturalWidth===512",
                    "QR generation"
                );
                await web.ExecuteScriptAsync(
                    "document.querySelectorAll('aside button')[7].click()"
                );
                await Task.Delay(250);
                await web.ExecuteScriptAsync(
                    "const fields=document.querySelectorAll('.fields select');fields[0].value='en';fields[0].dispatchEvent(new Event('change',{bubbles:true}));"
                );
                await Task.Delay(200);
                await web.ExecuteScriptAsync("document.querySelector('.sticky button').click()");
                await Eval("document.querySelector('h2').textContent==='Settings'", "settings UI");
                await Eval("document.body.innerText.includes('Official SHEREX website')", "official site action");
                await Eval("document.querySelector('.updates').innerText.includes('Check now')", "update settings control");
                if (new Library(root).Read<Settings>("settings").Lang != "en")
                    throw new Exception("settings persistence");
                Console.WriteLine("PASS settings persistence");
                await web.ExecuteScriptAsync(
                    "document.querySelectorAll('aside button')[5].click()"
                );
                await Eval(
                    "document.querySelector('h2').textContent==='Workflows'",
                    "English workflow screen"
                );
                await web.ExecuteScriptAsync(
                    "const after=document.querySelectorAll('.options select')[1];after.value='edit';after.dispatchEvent(new Event('change',{bubbles:true}))"
                );
                await Task.Delay(200);
                await web.ExecuteScriptAsync("document.querySelector('.sticky button').click()");
                await Task.Delay(450);
                if (new Library(root).Read<Settings>("settings").After != "edit")
                    throw new Exception("workflow");
                Console.WriteLine("PASS workflow preference");
            }
            catch (Exception e)
            {
                fault = e;
            }
            finally
            {
                shell.Close();
            }
        };
        Application.Run(shell);
        if (fault != null)
            throw fault;
    }
}
