using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Color_Chan.Discord.Core;
using Sodium;

namespace Color_Chan.Discord.Commands.Services.Implementations;

/// <inheritdoc />
public class DiscordInteractionAuthService : IDiscordInteractionAuthService
{
    private readonly byte[] _publicKeyBytes;

    /// <summary>
    ///     Initializes a new instance of <see cref="DiscordInteractionAuthService" />.
    /// </summary>
    /// <param name="discordTokens">The <see cref="DiscordTokens" /> containing all the necessary tokens.</param>
    public DiscordInteractionAuthService(DiscordTokens discordTokens)
    {
        _publicKeyBytes = Convert.FromHexString(discordTokens.PublicToken.AsSpan());
    }

    /// <inheritdoc />
    public bool VerifySignature(string signature, string timestamp, string rawBody)
    {
        var byteSig = Convert.FromHexString(signature.AsSpan());
        var byteBody = Encoding.Default.GetBytes($"{timestamp}{rawBody}");

        return PublicKeyAuth.VerifyDetached(byteSig, byteBody, _publicKeyBytes);
    }

    /// <inheritdoc />
    public async Task<bool> VerifySignatureAsync(string signature, string timestamp, Stream bodyStream)
    {
        // The signed message is the timestamp followed by the raw body: build it in a single buffer.
        var timeStampBytes = Encoding.UTF8.GetBytes(timestamp);
        using var message = new MemoryStream();
        message.Write(timeStampBytes);
        await bodyStream.CopyToAsync(message).ConfigureAwait(false);

        var byteSig = Convert.FromHexString(signature.AsSpan());
        return PublicKeyAuth.VerifyDetached(byteSig, message.ToArray(), _publicKeyBytes);
    }
}