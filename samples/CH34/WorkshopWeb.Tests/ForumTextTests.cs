using System.Text.Encodings.Web;
using WorkshopWeb.Forum;

namespace WorkshopWeb.Tests;

// 32.4: ami a látogató szövegéből az oldalra kerülhet.
public class ForumTextTests
{
    private readonly ForumText forumText = new();

    [Fact]
    public void Render_Markdown_BecomesHtml()
    {
        string html = Render("**Első** sor\nmásodik sor\n\n- egy\n- kettő");

        Assert.Contains("<strong>Első</strong> sor<br>", html);
        Assert.Contains("<li>kettő</li>", html);
    }

    [Theory]
    [InlineData("<script>alert(1)</script>")]
    [InlineData("<img src=x onerror=alert(1)>")]
    [InlineData("[katt](javascript:alert(1))")]
    [InlineData("[katt](&#106;avascript:alert(1))")]
    [InlineData("<javascript:alert(1)>")]
    [InlineData("[katt]\n\n[katt]: JaVaScRiPt:alert(1)")]
    [InlineData("[katt](data:text/html;base64,PHNjcmlwdD4=)")]
    [InlineData("![kép](https://gonosz.example/szamlalo.png)")]
    [InlineData("[katt](https://a.example \"x\" onmouseover=\"alert(1)\")")]
    public void Render_HostileText_StaysHarmless(string text)
    {
        string html = Render(text);

        Assert.DoesNotContain("<script", html);
        Assert.DoesNotContain("<img", html);
        Assert.DoesNotContain("href=\"java", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("href=\"data", html);
        Assert.DoesNotMatch("<[^>]+ on", html);
    }

    [Fact]
    public void Render_Link_GetsNofollow()
    {
        Assert.Contains("<a href=\"https://korong.example/x?a=1&amp;b=2\" rel=\"nofollow ugc noopener\">",
            Render("https://korong.example/x?a=1&b=2"));
    }

    [Theory]
    [InlineData(">")]
    [InlineData("[")]
    [InlineData("- ")]
    public void Render_TooDeepNesting_ShowsPlainText(string mark)
    {
        string text = string.Concat(Enumerable.Repeat(mark, 500)) + "<b>szöveg";

        Assert.EndsWith("&lt;b&gt;sz&#xF6;veg", Render(text));
    }

    [Fact]
    public void Quote_LeavesOutEarlierQuote()
    {
        string quote = ForumText.Quote("Anna", "> **Béla** írta:\n>\n> régi\n\nSzerintem is.");

        Assert.Equal("> **Anna** írta:\n>\n> \n> Szerintem is.\n\n", quote);
    }

    private string Render(string text)
    {
        StringWriter writer = new();
        forumText.Render(text).WriteTo(writer, HtmlEncoder.Default);
        return writer.ToString();
    }
}
