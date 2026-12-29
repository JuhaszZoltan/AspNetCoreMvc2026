using System.Net;
using System.Text;

namespace WorkshopWeb.Tests;

// 21.: hamis árfolyam-szolgáltatás.
// Az árfolyam-szolgáltatás helyén áll: nem megy ki hálózati kérés.
public class FakeRateServer : HttpMessageHandler
{
    public int Requests { get; private set; }
    public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
    public string Body { get; set; } =
        """{"date":"2026-12-24","base":"EUR","quote":"HUF","rate":250.0}""";

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests++;
        return Task.FromResult(new HttpResponseMessage(Status)
        {
            Content = new StringContent(Body, Encoding.UTF8, "application/json")
        });
    }
}
