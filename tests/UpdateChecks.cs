using System.IO;
using System.Text.Json;
using Sherex;

static class UpdateChecks
{
    public static void Run()
    {
        static void Check(bool ok, string label)
        {
            if (!ok) throw new Exception(label);
            Console.WriteLine("PASS updates " + label);
        }
        const string hash = "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";
        static object Release(string tag, bool draft=false, bool preview=true, string host=null, string digest=null)
            => new {
                tag_name=tag, draft, prerelease=preview,
                assets = digest == null ? Array.Empty<object>() : new object[]{
                    new {
                        name="Sherex-Setup.exe",state="uploaded",size=3,
                        browser_download_url=$"https://{host ?? "github.com"}/kadudevstudios/Sherex/releases/download/{tag}/Sherex-Setup.exe",
                        digest="sha256:"+digest
                    }
                }
            };
        static UpdateRelease Pick(string current,params object[] items)
            => Updates.Select(JsonSerializer.Serialize(items), current);
        var ten = Release("v1.0.0-rc.10",digest:hash);
        Check(Pick("2.0.0-alpha.1", Release("v2.0.0-alpha.10"), Release("v2.0.0-alpha.2"))?.Tag=="v2.0.0-alpha.10","numeric alpha");
        Check(Pick("2.0.0-alpha.1", Release("v2.0.0-rc.1"),Release("v2.0.0",preview:false))==null,"alpha channel isolated");
        Check(Pick("1.0.0-rc.2",Release("v2.0.0-alpha.1"))==null,"RC ignores alpha");
        var two = Release("v1.0.0-rc.2");
        var stable = Release("v1.0.0",preview:false);
        Check(Pick("1.0.0-rc.2", two, Release("v0.9.1-rc.2",preview:false)) == null,"no downgrade or repeat");
        Check(Pick("1.0.0-rc.2", Release("v1.0.1",draft:true), Release("v3.0.1"), Release("v1.0.0-rc.3/evil")) == null,"draft, invalid and untrusted tags");
        Check(Pick("1.0.0-rc.1",ten,two)?.Tag=="v1.0.0-rc.10","numeric rc order");
        Check(Pick("1.0.0-rc.2",stable,ten)?.Tag=="v1.0.0","stable supersedes rc");
        Check(Pick("1.0.0", Release("v2.0.0-rc.1",preview:false))==null,"stable channel skips rc");
        Check(Pick("1.0.0-rc.1",two) is {Hash:null},"source only");
        Check(Pick("1.0.0-rc.1",Release("v1.0.0-rc.3",host:"other.example",digest:hash)) is {Hash:null},"foreign installer refused");
        Check(Pick("1.0.0-rc.1",Release("v1.0.0-rc.3",digest:"broken")) is {Hash:null},"bad digest refused");
        Check(!Updates.AllowedRedirect(new Uri("https://release-assets.githubusercontent.com.example/file")) &&
            !Updates.AllowedRedirect(new Uri("http://release-assets.githubusercontent.com/file")) &&
            Updates.AllowedRedirect(new Uri("https://release-assets.githubusercontent.com/file")),"redirect policy");
        var valid=Pick("1.0.0-rc.2",ten)!;
        static bool Verified(string text,UpdateRelease release){
            using var stream=new MemoryStream(System.Text.Encoding.ASCII.GetBytes(text));
            try { Updates.Verify(stream,release,default).GetAwaiter().GetResult(); return true; }
            catch(InvalidDataException){return false;}
        }
        Check(Verified("abc",valid),"SHA256");
        Check(!Verified("aaa",valid) && !Verified("ab",valid),"tampering and truncation");
        Check(JsonSerializer.Deserialize<Settings>("{}")!.AutoUpdates,"legacy preferences");
    }
}
