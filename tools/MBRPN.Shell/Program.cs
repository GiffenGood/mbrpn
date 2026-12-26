// Finishes a published build so that the calculator is on screen before .NET has loaded:
//   MBRPN.Shell <publish wwwroot> <base href>
// It renders the real Calculator component to static HTML, puts that in index.html in place
// of the loading text, and inlines the stylesheet and interop script, so the first paint
// needs nothing but index.html itself.

using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MBRPN.Web.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: MBRPN.Shell <publish wwwroot> <base href>");
    return 1;
}
string root = args[0], baseHref = args[1];

var services = new ServiceCollection();
services.AddLogging();
services.AddSingleton<IJSRuntime, NoBrowser>();
await using var provider = services.BuildServiceProvider();
await using var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());
string shell = await renderer.Dispatcher.InvokeAsync(async () =>
    (await renderer.RenderComponentAsync<Calculator>(
        ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(Calculator.Loading)] = true }))).ToHtmlString());

string indexPath = Path.Combine(root, "index.html");
string html = File.ReadAllText(indexPath);
string css = File.ReadAllText(Path.Combine(root, "css", "mbrpn.css"));
string js = File.ReadAllText(Path.Combine(root, "js", "interop.js"));

html = ReplaceOnce(html, """<base href="/" />""", $"""<base href="{baseHref}" />""");
html = ReplaceOnce(html, """<link rel="stylesheet" href="css/mbrpn.css" />""", $"<style>{css}</style>");
html = ReplaceOnce(html, """<script src="js/interop.js"></script>""", $"<script>{js}</script>");
html = ReplaceOnce(html, """<div class="app-loading">MB-RPN loading…</div>""", $"<div data-shell>{shell}</div>");
File.WriteAllText(indexPath, html);

// The browser installs a new service worker only when this file changes. Its asset list
// covers everything but the edits made above.
string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(html)));
File.AppendAllText(Path.Combine(root, "service-worker.js"), $"\n/* index.html: {hash} */\n");

Console.WriteLine($"index.html: {html.Length / 1024} KB with the calculator in it");
return 0;

static string ReplaceOnce(string text, string old, string replacement)
{
    int count = Regex.Count(text, Regex.Escape(old));
    return count == 1
        ? text.Replace(old, replacement)
        : throw new InvalidOperationException($"Expected exactly one {old} in index.html, found {count} - layout changed?");
}

internal sealed class NoBrowser : IJSRuntime
{
    public ValueTask<T> InvokeAsync<T>(string identifier, object?[]? args) =>
        throw new InvalidOperationException("No browser while rendering the shell.");

    public ValueTask<T> InvokeAsync<T>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
        InvokeAsync<T>(identifier, args);
}
