using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Commands.Services.Implementations;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Rest.Models.Interaction;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Services.Implementations;

[TestFixture]
public class SlashCommandPathResolverTests
{
    [Test]
    public void Should_resolve_top_level_command_without_options()
    {
        var data = new DiscordInteractionRequest(new DiscordInteractionRequestData { Name = "ping" });

        var path = SlashCommandPathResolver.Resolve(data);

        path.Names.ShouldBe(new[] { "ping" });
        path.Options.ShouldBeNull();
    }

    [Test]
    public void Should_resolve_top_level_command_with_options()
    {
        var data = new DiscordInteractionRequest(
            new DiscordInteractionRequestData
            {
                Name = "echo",
                Options = new List<DiscordInteractionOptionData>
                {
                    new() { Name = "text", Type = DiscordApplicationCommandOptionType.String },
                    new() { Name = "times", Type = DiscordApplicationCommandOptionType.Integer }
                }
            }
        );

        var path = SlashCommandPathResolver.Resolve(data);

        path.Names.ShouldBe(new[] { "echo" });
        path.Options!.Select(x => x.Name).ShouldBe(new[] { "text", "times" });
    }

    [Test]
    public void Should_resolve_sub_command()
    {
        var data = new DiscordInteractionRequest(
            new DiscordInteractionRequestData
            {
                Name = "role",
                Options = new List<DiscordInteractionOptionData>
                {
                    new()
                    {
                        Name = "add",
                        Type = DiscordApplicationCommandOptionType.SubCommand,
                        SubOptions = new List<DiscordInteractionOptionData>
                        {
                            new() { Name = "name", Type = DiscordApplicationCommandOptionType.String }
                        }
                    }
                }
            }
        );

        var path = SlashCommandPathResolver.Resolve(data);

        path.Names.ShouldBe(new[] { "role", "add" });
        path.Options!.Select(x => x.Name).ShouldBe(new[] { "name" });
    }

    [Test]
    public void Should_resolve_sub_command_in_group()
    {
        var data = new DiscordInteractionRequest(
            new DiscordInteractionRequestData
            {
                Name = "settings",
                Options = new List<DiscordInteractionOptionData>
                {
                    new()
                    {
                        Name = "colour",
                        Type = DiscordApplicationCommandOptionType.SubCommandGroup,
                        SubOptions = new List<DiscordInteractionOptionData>
                        {
                            new()
                            {
                                Name = "set",
                                Type = DiscordApplicationCommandOptionType.SubCommand,
                                SubOptions = new List<DiscordInteractionOptionData>
                                {
                                    new() { Name = "value", Type = DiscordApplicationCommandOptionType.String }
                                }
                            }
                        }
                    }
                }
            }
        );

        var path = SlashCommandPathResolver.Resolve(data);

        path.Names.ShouldBe(new[] { "settings", "colour", "set" });
        path.Options!.Select(x => x.Name).ShouldBe(new[] { "value" });
    }
}