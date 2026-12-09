using System.Text;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Commands.Services;
using Color_Chan.Discord.Configurations;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Parsers.Interfaces;
using Color_Chan.Discord.Rest.Models.Interaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Color_Chan.Discord.Controllers;

/// <summary>
///     The api controller that will receive all the interaction events from discord.
/// </summary>
[ApiController]
[ApiVersion("1")]
[Route("api/v{apiVersion}/discord")]
public class DiscordInteractionController : ControllerBase
{
    private const string SignatureHeader = "X-Signature-Ed25519";
    private const string TimeStampHeader = "X-Signature-Timestamp";
    private const string ReturnContentType = "application/json";
    private readonly IDiscordInteractionAuthService _authService;
    private readonly InteractionsConfiguration _configuration;
    private readonly IDiscordInteractionParser _discordInteractionParser;
    private readonly IInteractionDispatcher _dispatcher;
    private readonly ILogger<DiscordInteractionController> _logger;
    private readonly IInteractionResponseSender _responseSender;

    /// <summary>
    ///     Initializes a new instance of <see cref="DiscordInteractionController" />.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="authService">The <see cref="IDiscordInteractionAuthService" /> that will verify the request.</param>
    /// <param name="discordInteractionParser">The parser for all the discord interactions.</param>
    /// <param name="dispatcher">Sends the interaction to the handler that can handle it.</param>
    /// <param name="responseSender">Delivers the response of the handler to Discord.</param>
    /// <param name="configuration">The configurations for interactions.</param>
    public DiscordInteractionController(
        ILogger<DiscordInteractionController> logger,
        IDiscordInteractionAuthService authService,
        IDiscordInteractionParser discordInteractionParser,
        IInteractionDispatcher dispatcher,
        IInteractionResponseSender responseSender,
        IOptions<InteractionsConfiguration> configuration
    )
    {
        _logger = logger;
        _authService = authService;
        _discordInteractionParser = discordInteractionParser;
        _dispatcher = dispatcher;
        _responseSender = responseSender;
        _configuration = configuration.Value;
    }

    /// <summary>
    ///     Handles an interaction event from discord.
    /// </summary>
    /// <returns>
    ///     An <see cref="ActionResult" /> with the json result of the request.
    /// </returns>
    [AllowAnonymous]
    [HttpPost("interaction")]
    public async Task<ActionResult> HandleInteractionRequestAsync()
    {
        if (!await ValidateSignatureAsync().ConfigureAwait(false))
        {
            _logger.LogWarning("Interaction {Id} : Failed to verify interaction command", "unknown");
            return Unauthorized("Failed to verify signatures");
        }

        var interactionData = await _discordInteractionParser.ParseInteractionAsync(Request.Body).ConfigureAwait(false);
        _logger.LogDebug("Interaction {Id} : Verified", interactionData.Id.ToString());

        var interaction = new DiscordInteraction(interactionData);
        var response = await _dispatcher.DispatchAsync(interaction).ConfigureAwait(false);
        if (response is null) return StatusCode(StatusCodes.Status500InternalServerError);

        var sendResult = await _responseSender.SendAsync(interaction, response).ConfigureAwait(false);
        if (!sendResult.IsSuccessful) return StatusCode(StatusCodes.Status500InternalServerError, sendResult.ErrorResult);

        // No body means the response was already delivered through the REST API.
        return sendResult.Entity is null ? Ok() : SerializeResult(sendResult.Entity);
    }

    private async Task<bool> ValidateSignatureAsync()
    {
        // Check if the request has the headers needed for verification.
        if (!Request.Headers.TryGetValue(SignatureHeader, out var signature) || !Request.Headers.TryGetValue(TimeStampHeader, out var timeStamp))
        {
            return false;
        }

        if (_configuration.VerifyInteractions && !await _authService.VerifySignatureAsync(signature.ToString(), timeStamp.ToString(), Request.Body).ConfigureAwait(false))
        {
            return false;
        }

        return true;
    }

    private ContentResult SerializeResult(DiscordInteractionResponseData data)
    {
        var json = _discordInteractionParser.SerializeInteraction(data);
        return Content(json, ReturnContentType, Encoding.UTF8);
    }
}
