using System;
using System.Net.Http;
using Color_Chan.Discord.Rest.Extensions;
using Microsoft.Extensions.Http.Logging;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Rest;

/// <summary>
///     Logs the requests to Discord without the interaction tokens. The default logger of the <see cref="HttpClient" />
///     logs the full path, which contains the token.
/// </summary>
internal class DiscordHttpClientLogger : IHttpClientLogger
{
    private readonly ILogger<DiscordHttpClientLogger> _logger;

    /// <summary>
    ///     Initializes a new instance of <see cref="DiscordHttpClientLogger" />.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public DiscordHttpClientLogger(ILogger<DiscordHttpClientLogger> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public object? LogRequestStart(HttpRequestMessage request)
    {
        return null;
    }

    /// <inheritdoc />
    public void LogRequestStop(object? context, HttpRequestMessage request, HttpResponseMessage response, TimeSpan elapsed)
    {
        if (!_logger.IsEnabled(LogLevel.Debug))
        {
            return;
        }

        _logger.LogDebug(
            "{Method} {Path} responded {StatusCode} in {Elapsed}ms",
            request.Method,
            GetPath(request),
            (int)response.StatusCode,
            elapsed.TotalMilliseconds
        );
    }

    /// <inheritdoc />
    public void LogRequestFailed(object? context, HttpRequestMessage request, HttpResponseMessage? response, Exception exception, TimeSpan elapsed)
    {
        if (!_logger.IsEnabled(LogLevel.Debug))
        {
            return;
        }

        _logger.LogDebug(exception, "{Method} {Path} failed after {Elapsed}ms", request.Method, GetPath(request), elapsed.TotalMilliseconds);
    }

    private static string? GetPath(HttpRequestMessage request)
    {
        return request.RequestUri?.AbsolutePath.RedactInteractionToken();
    }
}