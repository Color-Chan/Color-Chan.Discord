using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Color_Chan.Discord.Core;
using Sodium;

namespace Color_Chan.Discord.Commands.Services.Implementations;

/// <inheritdoc />
public class DiscordInteractionAuthService : IDiscordInteractionAuthService
{
    private const int PublicKeyLength = 32;
    private const int SignatureLength = 64;

    private readonly byte[] _publicKeyBytes;

    /// <summary>
    ///     Initializes a new instance of <see cref="DiscordInteractionAuthService" />.
    /// </summary>
    /// <param name="discordTokens">The <see cref="DiscordTokens" /> containing all the necessary tokens.</param>
    /// <exception cref="ArgumentException">Thrown when the public key is not a hex string of 64 characters.</exception>
    public DiscordInteractionAuthService(DiscordTokens discordTokens)
    {
        if (!TryParseHex(discordTokens.PublicToken, PublicKeyLength, out var publicKeyBytes))
        {
            throw new ArgumentException("The public key of the application must be a hex string of 64 characters.", nameof(discordTokens));
        }

        _publicKeyBytes = publicKeyBytes;
    }

    /// <inheritdoc />
    public bool VerifySignature(string signature, string timestamp, string rawBody)
    {
        if (!TryParseHex(signature, SignatureLength, out var byteSig))
        {
            return false;
        }

        var byteBody = Encoding.Default.GetBytes($"{timestamp}{rawBody}");

        return PublicKeyAuth.VerifyDetached(byteSig, byteBody, _publicKeyBytes);
    }

    /// <inheritdoc />
    public async Task<bool> VerifySignatureAsync(string signature, string timestamp, Stream bodyStream)
    {
        if (!TryParseHex(signature, SignatureLength, out var byteSig))
        {
            return false;
        }

        // The signed message is the timestamp followed by the raw body: build it in a single buffer.
        var timeStampBytes = Encoding.UTF8.GetBytes(timestamp);
        using var message = new MemoryStream();
        message.Write(timeStampBytes);
        await bodyStream.CopyToAsync(message).ConfigureAwait(false);

        return PublicKeyAuth.VerifyDetached(byteSig, message.ToArray(), _publicKeyBytes);
    }

    private static bool TryParseHex(string hex, int length, [NotNullWhen(true)] out byte[]? bytes)
    {
        bytes = null;
        if (hex.Length != length * 2)
        {
            return false;
        }

        var buffer = new byte[length];
        if (Convert.FromHexString(hex, buffer, out _, out _) != OperationStatus.Done)
        {
            return false;
        }

        bytes = buffer;
        return true;
    }
}