using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Color_Chan.Discord.Services;

/// <summary>
///     Validates the signature of an incoming interaction request.
/// </summary>
public interface IInteractionSignatureValidator
{
    /// <summary>
    ///     Checks whether <paramref name="request" /> has the signature headers and, when verification is enabled,
    ///     whether the signature is valid for the request body.
    /// </summary>
    /// <param name="request">The incoming interaction request.</param>
    /// <returns>Whether the request may be handled.</returns>
    Task<bool> IsValidAsync(HttpRequest request);
}