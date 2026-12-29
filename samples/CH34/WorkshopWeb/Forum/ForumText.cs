using System.Text.Encodings.Web;
using AngleSharp.Html.Dom;
using Ganss.Xss;
using Markdig;
using Microsoft.AspNetCore.Html;

namespace WorkshopWeb.Forum;

// 32.4: a beírt szövegből biztonságos HTML. Az egyetlen hely, ahol
// a látogató szövege nem kódolva kerül az oldalra.
public class ForumText
{
    private readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .UseAutoLinks()
        // Aki Entert üt, új sort vár.
        .UseSoftlineBreakAsHardlineBreak()
        .Build();

    private readonly HtmlSanitizer sanitizer = CreateSanitizer();

    public IHtmlContent Render(string text)
    {
        try
        {
            string html = Markdown.ToHtml(text, pipeline);
            return new HtmlString(sanitizer.Sanitize(html));
        }
        catch (ArgumentException)
        {
            // Kétszáz > egymás után: a Markdig ennyi egymásba ágyazást nem vállal.
            // Egyetlen ilyen hozzászólás az egész témát elérhetetlenné tenné.
            return new HtmlString(HtmlEncoder.Default.Encode(text));
        }
    }

    // Idézet: minden sor elé > kerül. Az idézetben lévő idézet kimarad,
    // különben tíz válasz után csak az látszana.
    public static string Quote(string nickname, string text)
    {
        IEnumerable<string> lines = text.ReplaceLineEndings("\n").Split('\n')
            .Where(line => !line.StartsWith('>'))
            .Select(line => $"> {line}");
        return $"> **{nickname}** írta:\n>\n{string.Join("\n", lines)}\n\n";
    }

    // Csak az marad meg, ami itt fel van sorolva.
    private static HtmlSanitizer CreateSanitizer()
    {
        HtmlSanitizer sanitizer = new(new HtmlSanitizerOptions
        {
            AllowedTags = new HashSet<string>
            {
                "p", "br", "strong", "em", "a", "ul", "ol", "li", "blockquote", "code", "pre"
            },
            AllowedAttributes = new HashSet<string> { "href", "rel" },
            AllowedSchemes = new HashSet<string> { "http", "https", "mailto" },
            UriAttributes = new HashSet<string> { "href" }
        })
        {
            // A tiltott címsorból sima szöveg lesz, nem tűnik el.
            KeepChildNodes = true
        };
        sanitizer.PostProcessNode += (_, e) =>
        {
            // A kereső ne jutalmazza a fórumba szórt reklámlinkeket.
            if (e.Node is IHtmlAnchorElement link)
            {
                link.SetAttribute("rel", "nofollow ugc noopener");
            }
        };
        return sanitizer;
    }
}
