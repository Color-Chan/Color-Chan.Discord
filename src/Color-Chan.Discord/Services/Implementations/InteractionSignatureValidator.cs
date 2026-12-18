using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Color_Chan.Discord.Services.Implementations;

/// <inheritdoc />
public class InteractionSignatureValidator : IInteractionSignatureValidator
{
    /// <summary>
    ///     The header that contains the Ed25519 signature of the request.
    /// </summary>
    public const string SignatureHeader = "X-Signature-Ed25519";

    /// <summary>
    ///     The header that contains the timestamp the signature was made with.
    /// </summary>
    public const string TimeStampHeader = "X-Signature-Timestamp";

    private readonly IDiscordInteractionAuthService _authService;
    private readonly InteractionsConfiguration _configuration;

    /// <summary>
    ///     Initializes a new instance of <see cref="InteractionSignatureValidator" />.
    /// </summary>
    /// <param name="authService">The service that verifies the signature itself.</param>
    /// <param name="configuration">The configurations for interactions.</param>
    public InteractionSignatureValidator(IDiscordInteractionAuthService authService, IOptions<InteractionsConfiguration> configuration)
    {
        _authService = authService;
        _configuration = configuration.Value;
    }

    /// <inheritdoc />
    public async Task<bool> IsValidAsync(HttpRequest request)
    {
        // The headers are required, even when verification is disabled.
        if (!request.Headers.TryGetValue(SignatureHeader, out var signature) || !request.Headers.TryGetValue(TimeStampHeader, out var timeStamp))
        {
            return false;
        }

        if (!_configuration.VerifyInteractions)
        {
            return true;
        }

        return await _authService.VerifySignatureAsync(signature.ToString(), timeStamp.ToString(), request.Body).ConfigureAwait(false);
    }
}