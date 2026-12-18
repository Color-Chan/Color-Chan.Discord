using System.IO;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Configurations;
using Color_Chan.Discord.Services.Implementations;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Tests.Services.Implementations;

[TestFixture]
public class InteractionSignatureValidatorTests
{
    [SetUp]
    public void SetUp()
    {
        _authServiceMock = new Mock<IDiscordInteractionAuthService>();
    }

    private Mock<IDiscordInteractionAuthService> _authServiceMock = null!;

    [TestCase(true)]
    [TestCase(false)]
    public async Task Should_return_signature_check_result_when_verification_is_enabled(bool signatureIsValid)
    {
        _authServiceMock
            .Setup(x => x.VerifySignatureAsync("signature", "timestamp", It.IsAny<Stream>()))
            .ReturnsAsync(signatureIsValid);

        var isValid = await CreateValidator(true).IsValidAsync(CreateRequest(true, true));

        isValid.ShouldBe(signatureIsValid);
    }

    [Test]
    public async Task Should_skip_signature_check_when_verification_is_disabled()
    {
        var isValid = await CreateValidator(false).IsValidAsync(CreateRequest(true, true));

        isValid.ShouldBeTrue();
        _authServiceMock.Verify(x => x.VerifySignatureAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Stream>()), Times.Never);
    }

    [TestCase(false, true)]
    [TestCase(true, false)]
    [TestCase(false, false)]
    public async Task Should_reject_request_without_signature_headers(bool withSignature, bool withTimestamp)
    {
        // The headers are required even when verification is disabled.
        var isValid = await CreateValidator(false).IsValidAsync(CreateRequest(withSignature, withTimestamp));

        isValid.ShouldBeFalse();
    }

    private InteractionSignatureValidator CreateValidator(bool verifyInteractions)
    {
        var configuration = Options.Create(new InteractionsConfiguration { VerifyInteractions = verifyInteractions });
        return new InteractionSignatureValidator(_authServiceMock.Object, configuration);
    }

    private static HttpRequest CreateRequest(bool withSignature, bool withTimestamp)
    {
        var request = new DefaultHttpContext().Request;
        if (withSignature)
        {
            request.Headers[InteractionSignatureValidator.SignatureHeader] = "signature";
        }

        if (withTimestamp)
        {
            request.Headers[InteractionSignatureValidator.TimeStampHeader] = "timestamp";
        }

        return request;
    }
}