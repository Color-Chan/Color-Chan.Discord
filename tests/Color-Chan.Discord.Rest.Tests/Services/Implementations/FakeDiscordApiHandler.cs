using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Color_Chan.Discord.Rest.Tests.Services.Implementations;

/// <summary>
///     Answers requests with the JSON that was added for the end of their path, so the real REST client can be used.
/// </summary>
public class FakeDiscordApiHandler : HttpMessageHandler
{
    private readonly Dictionary<string, (HttpStatusCode StatusCode, string Json)> _responses = new();

    public List<string> RequestedPaths { get; } = [];

    public void SetResponse(string path, string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        _responses[path] = (statusCode, json);
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var requestPath = request.RequestUri!.AbsolutePath;
        var (path, response) = _responses.Single(x => requestPath.EndsWith($"/{x.Key}"));
        RequestedPaths.Add(path);

        return Task.FromResult(
            new HttpResponseMessage(response.StatusCode)
            {
                Content = new StringContent(response.Json, Encoding.UTF8, "application/json")
            }
        );
    }
}