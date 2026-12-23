using System.Threading.Tasks;
using Color_Chan.Discord.Commands.InteractionHandlers;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Filters;
using Color_Chan.Discord.Parsers.Interfaces;
using Color_Chan.Discord.Rest.Models.Interaction;
using Color_Chan.Discord.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Color_Chan.Discord.Controllers;

/// <summary>
///     The api controller that will receive all the interaction events from discord.
/// </summary>
[ApiController]
[ApiVersion("1")]
[Route("api/v{apiVersion}/discord")]
public class DiscordInteractionController : ControllerBase
{
    private const string ReturnContentType = "application/json";
    private readonly IDiscordInteractionParser _discordInteractionParser;
    private readonly IInteractionDispatcher _dispatcher;
    private readonly ILogger<DiscordInteractionController> _logger;
    private readonly IInteractionResponseSender _responseSender;
    private readonly IInteractionSignatureValidator _signatureValidator;

    /// <summary>
    ///     Initializes a new instance of <see cref="DiscordInteractionController" />.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="signatureValidator">Validates the signature of the request.</param>
    /// <param name="discordInteractionParser">The parser for all the discord interactions.</param>
    /// <param name="dispatcher">Sends the interaction to the handler that can handle it.</param>
    /// <param name="responseSender">Delivers the response of the handler to Discord.</param>
    public DiscordInteractionController(
        ILogger<DiscordInteractionController> logger,
        IInteractionSignatureValidator signatureValidator,
        IDiscordInteractionParser discordInteractionParser,
        IInteractionDispatcher dispatcher,
        IInteractionResponseSender responseSender
    )
    {
        _logger = logger;
        _signatureValidator = signatureValidator;
        _discordInteractionParser = discordInteractionParser;
        _dispatcher = dispatcher;
        _responseSender = responseSender;
    }

    /// <summary>
    ///     Handles an interaction event from discord.
    /// </summary>
    /// <returns>
    ///     An <see cref="ActionResult" /> with the json result of the request.
    /// </returns>
    [AllowAnonymous]
    [HttpPost("interaction")]
    [TypeFilter(typeof(InteractionBodySizeFilter))]
    public async Task<ActionResult> HandleInteractionRequestAsync()
    {
        if (!await _signatureValidator.IsValidAsync(Request).ConfigureAwait(false))
        {
            _logger.LogWarning("Interaction {Id} : Failed to verify interaction command", "unknown");
            return Unauthorized("Failed to verify signatures");
        }

        var interactionData = await _discordInteractionParser.ParseInteractionAsync(Request.Body).ConfigureAwait(false);
        _logger.LogDebug("Interaction {Id} : Verified", interactionData.Id);

        var interaction = new DiscordInteraction(interactionData);
        var response = await _dispatcher.DispatchAsync(interaction).ConfigureAwait(false);
        if (response is null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }

        var sendResult = await _responseSender.SendAsync(interaction, response).ConfigureAwait(false);
        if (!sendResult.IsSuccessful)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, sendResult.ErrorResult);
        }

        // No body means the response was already delivered through the REST API.
        return sendResult.Entity is null ? Ok() : SerializeResult(sendResult.Entity);
    }

    private FileContentResult SerializeResult(DiscordInteractionResponseData data)
    {
        // Serialize straight to UTF-8, instead of building a string that has to be encoded again.
        var json = _discordInteractionParser.SerializeInteractionToUtf8(data);
        return File(json, ReturnContentType);
    }
}