using System;
using System.Threading.Tasks;
using Color_Chan.Discord.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace Color_Chan.Discord.Filters;

/// <summary>
///     Rejects requests with a body that is larger than <see cref="InteractionsConfiguration.MaxRequestBodySize" />.
/// </summary>
internal sealed class InteractionBodySizeFilter : IAsyncResourceFilter
{
    private readonly long _maxRequestBodySize;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionBodySizeFilter" />.
    /// </summary>
    /// <param name="configuration">The configurations for interactions.</param>
    public InteractionBodySizeFilter(IOptions<InteractionsConfiguration> configuration)
    {
        _maxRequestBodySize = configuration.Value.MaxRequestBodySize;
    }

    /// <inheritdoc />
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        if (context.HttpContext.Request.ContentLength > _maxRequestBodySize)
        {
            context.Result = new StatusCodeResult(StatusCodes.Status413PayloadTooLarge);
            return;
        }

        // A chunked request has no content length, so the server has to enforce the limit while the body is read.
        var sizeFeature = context.HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (sizeFeature is { IsReadOnly: false })
        {
            sizeFeature.MaxRequestBodySize = Math.Min(sizeFeature.MaxRequestBodySize ?? long.MaxValue, _maxRequestBodySize);
        }

        var executedContext = await next().ConfigureAwait(false);
        if (executedContext.Exception is BadHttpRequestException exception && !context.HttpContext.Response.HasStarted)
        {
            // The server throws this when the body is too large or invalid, which is not an error of the application.
            executedContext.ExceptionHandled = true;
            context.HttpContext.Response.StatusCode = exception.StatusCode;
        }
    }
}
