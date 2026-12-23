using Color_Chan.Discord.Commands.Attributes.ProvidedRequirements;
using Color_Chan.Discord.Core.Common.API.DataModels;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations.Builders.Modules;

[RequireUserPermission(DiscordPermission.Administrator)]
public class InheritedComponentModule : SharedComponentModule;