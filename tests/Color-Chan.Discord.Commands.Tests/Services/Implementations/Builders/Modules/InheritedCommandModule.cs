using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;

[RequireUserPermission(DiscordPermission.Administrator)]
[SlashCommandGuild(1)]
public class InheritedCommandModule : SharedCommandModule;