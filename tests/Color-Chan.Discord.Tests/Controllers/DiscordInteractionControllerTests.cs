using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Color_Chan.Discord.Controllers;
using Color_Chan.Discord.Extensions;
using Color_Chan.Discord.Services.Implementations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Shouldly;
using Sodium;

namespace Color_Chan.Discord.Tests.Controllers;

/// <summary>
///     Runs the controller on a local web server, because the server enforces the size limit while the body is read.
/// </summary>
[TestFixture]
public class DiscordInteractionControllerTests
{
    private const int MaxRequestBodySize = 10_000;
    private const string Timestamp = "1700000000";

    private readonly KeyPair _keyPair = PublicKeyAuth.GenerateKeyPair();
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUpAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddControllers().AddApplicationPart(typeof(DiscordInteractionController).Assembly);
        builder.Services.AddColorChanDiscord(
            "TOKEN",
            Convert.ToHexString(_keyPair.PublicKey),
            1,
            configuration => configuration.MaxRequestBodySize = MaxRequestBodySize
        );

        _app = builder.Build();
        _app.UseColorChanDiscord();
        _app.MapControllers();
        await _app.StartAsync();
        _client = new HttpClient { BaseAddress = new Uri(_app.Urls.Single()) };
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDownAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task Should_accept_a_request_within_the_limit(bool chunked)
    {
        // Arrange
        // The server also counts the framing of a chunked body, so stay a bit below the limit.
        var body = CreatePing(MaxRequestBodySize - 100);

        // Act
        using var response = await SendAsync(body, Sign(body), chunked);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).ShouldContain("\"type\":1");
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task Should_reject_a_request_over_the_limit(bool chunked)
    {
        // Arrange
        var body = CreatePing(MaxRequestBodySize + 1);

        // Act
        using var response = await SendAsync(body, Sign(body), chunked);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.RequestEntityTooLarge);
    }

    [TestCase("z")]
    [TestCase("")]
    public async Task Should_reject_a_malformed_signature(string signature)
    {
        // Act
        using var response = await SendAsync(CreatePing(100), signature, false);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    private async Task<HttpResponseMessage> SendAsync(string body, string signature, bool chunked)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/v1/discord/interaction");
        request.Content = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(body)));
        request.Headers.TransferEncodingChunked = chunked;
        request.Headers.TryAddWithoutValidation(InteractionSignatureValidator.SignatureHeader, signature);
        request.Headers.TryAddWithoutValidation(InteractionSignatureValidator.TimeStampHeader, Timestamp);
        return await _client.SendAsync(request);
    }

    private string Sign(string body)
    {
        return Convert.ToHexString(PublicKeyAuth.SignDetached($"{Timestamp}{body}", _keyPair.PrivateKey));
    }

    private static string CreatePing(int size)
    {
        return """{"id":"1","application_id":"1","type":1,"token":"token","version":1}""".PadRight(size);
    }
}