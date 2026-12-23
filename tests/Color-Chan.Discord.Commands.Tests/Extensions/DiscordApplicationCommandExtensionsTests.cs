using System;
using System.Collections.Generic;
using System.Linq;
using Color_Chan.Discord.Commands.Extensions;
using Color_Chan.Discord.Core.Common.API.DataModels;
using Color_Chan.Discord.Core.Common.API.DataModels.Application;
using Color_Chan.Discord.Core.Common.API.DataModels.Interaction;
using Color_Chan.Discord.Core.Common.API.Params.Application;
using Color_Chan.Discord.Core.Common.Models;
using Color_Chan.Discord.Rest.Models.Application;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Commands.Tests.Extensions;

[TestFixture]
public class DiscordApplicationCommandExtensionsTests
{
    [SetUp]
    public void SetUp()
    {
        NewCommands = new List<DiscordCreateApplicationCommand>
        {
            new()
            {
                Description = "Command1",
                Name = "commandName",
                Options = new List<DiscordApplicationCommandOptionData>
                {
                    new()
                    {
                        Name = "choice1",
                        Description = "choiceDesc1",
                        Type = DiscordApplicationCommandOptionType.Channel,
                        IsRequired = true,
                        Choices = new List<DiscordApplicationCommandOptionChoiceData>
                        {
                            new()
                            {
                                Name = "name1",
                                Value = "value1"
                            },
                            new()
                            {
                                Name = "name2",
                                Value = "value2"
                            },
                            new()
                            {
                                Name = "name3",
                                Value = "value3"
                            },
                            new()
                            {
                                Name = "name4",
                                Value = "value4"
                            }
                        }
                    },
                    new()
                    {
                        Name = "choice2",
                        Description = "choiceDesc2",
                        Type = DiscordApplicationCommandOptionType.Channel,
                        IsRequired = true,
                        Choices = new List<DiscordApplicationCommandOptionChoiceData>
                        {
                            new()
                            {
                                Name = "name1",
                                Value = "value1"
                            },
                            new()
                            {
                                Name = "name2",
                                Value = "value2"
                            },
                            new()
                            {
                                Name = "name3",
                                Value = "value3"
                            },
                            new()
                            {
                                Name = "name4",
                                Value = "value4"
                            }
                        }
                    },
                    new()
                    {
                        Name = "group",
                        Description = "sub command group",
                        Type = DiscordApplicationCommandOptionType.SubCommandGroup,
                        SubOptions = new List<DiscordApplicationCommandOptionData>
                        {
                            new()
                            {
                                Name = "subCommand",
                                Description = "sub command description test",
                                Type = DiscordApplicationCommandOptionType.SubCommand,
                                IsRequired = true,
                                SubOptions = new List<DiscordApplicationCommandOptionData>
                                {
                                    new()
                                    {
                                        Name = "role",
                                        Description = "The role name",
                                        IsRequired = false,
                                        Type = DiscordApplicationCommandOptionType.String,
                                        Choices = new List<DiscordApplicationCommandOptionChoiceData>
                                        {
                                            new()
                                            {
                                                Name = "name1",
                                                Value = 123
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };

        ExistingCommands = new List<DiscordApplicationCommandData>
        {
            new()
            {
                Description = "Command1",
                Name = "commandName",
                Options = new List<DiscordApplicationCommandOptionData>
                {
                    new()
                    {
                        Name = "choice1",
                        Description = "choiceDesc1",
                        Type = DiscordApplicationCommandOptionType.Channel,
                        IsRequired = true,
                        Choices = new List<DiscordApplicationCommandOptionChoiceData>
                        {
                            new()
                            {
                                Name = "name1",
                                Value = "value1"
                            },
                            new()
                            {
                                Name = "name2",
                                Value = "value2"
                            },
                            new()
                            {
                                Name = "name3",
                                Value = "value3"
                            },
                            new()
                            {
                                Name = "name4",
                                Value = "value4"
                            }
                        }
                    },
                    new()
                    {
                        Name = "choice2",
                        Description = "choiceDesc2",
                        Type = DiscordApplicationCommandOptionType.Channel,
                        IsRequired = true,
                        Choices = new List<DiscordApplicationCommandOptionChoiceData>
                        {
                            new()
                            {
                                Name = "name1",
                                Value = "value1"
                            },
                            new()
                            {
                                Name = "name2",
                                Value = "value2"
                            },
                            new()
                            {
                                Name = "name3",
                                Value = "value3"
                            },
                            new()
                            {
                                Name = "name4",
                                Value = "value4"
                            }
                        }
                    },
                    new()
                    {
                        Name = "group",
                        Description = "sub command group",
                        Type = DiscordApplicationCommandOptionType.SubCommandGroup,
                        SubOptions = new List<DiscordApplicationCommandOptionData>
                        {
                            new()
                            {
                                Name = "subCommand",
                                Description = "sub command description test",
                                Type = DiscordApplicationCommandOptionType.SubCommand,
                                IsRequired = true,
                                SubOptions = new List<DiscordApplicationCommandOptionData>
                                {
                                    new()
                                    {
                                        Name = "role",
                                        Description = "The role name",
                                        IsRequired = null,
                                        Type = DiscordApplicationCommandOptionType.String,
                                        Choices = new List<DiscordApplicationCommandOptionChoiceData>
                                        {
                                            new()
                                            {
                                                Name = "name1",
                                                Value = 123
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };
    }

    private List<DiscordCreateApplicationCommand> NewCommands { get; set; } = null!;

    private static List<DiscordApplicationCommandData> ExistingCommands { get; set; } = null!;

    [Test]
    public void Should_not_detect_any_new_commands()
    {
        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldBeEmpty();
    }

    [Test]
    public void Should_detect_new_choices()
    {
        // Arrange
        NewCommands[0].Options!.FirstOrDefault()!.Choices = NewCommands[0].Options!.FirstOrDefault()!.Choices!.Append(
            new DiscordApplicationCommandOptionChoiceData
            {
                Name = "choice5",
                Value = "choiceValue5"
            }
        );

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_option()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Options = new List<DiscordApplicationCommandOptionData>(NewCommands[0].Options!)
            {
                new()
                {
                    Name = "test",
                    Description = "test"
                }
            }
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_deleted_options()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Options = new List<DiscordApplicationCommandOptionData>()
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_options()
    {
        // Arrange
        ExistingCommands[0] = ExistingCommands[0] with
        {
            Options = null
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_command_with_name()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Name = "newName"
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_command_with_desc()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Description = "new desc"
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [TestCaseSource(nameof(GetUpdatedSettings))]
    public void Should_detect_updated_settings(DiscordCreateApplicationCommand newSettings, DiscordApplicationCommandData existingSettings)
    {
        // Act
        var result = GetUpdatedCommands(newSettings, existingSettings);

        // Assert
        var (_, isNew, commandId) = result.ShouldHaveSingleItem();
        isNew.ShouldBeFalse();
        commandId.ShouldBe(5ul);
    }

    [TestCaseSource(nameof(GetUnchangedSettings))]
    public void Should_not_detect_unchanged_settings(DiscordCreateApplicationCommand newSettings, DiscordApplicationCommandData existingSettings)
    {
        // Act
        var result = GetUpdatedCommands(newSettings, existingSettings);

        // Assert
        result.ShouldBeEmpty();
    }

    private static List<Tuple<DiscordCreateApplicationCommand, bool, ulong?>> GetUpdatedCommands(DiscordCreateApplicationCommand newSettings, DiscordApplicationCommandData existingSettings)
    {
        var newCommand = newSettings with { Name = "name", Description = "desc", Options = [] };
        var existingCommand = new DiscordApplicationCommand(existingSettings with { Id = 5, Name = "name", Description = "desc" });

        return new List<DiscordCreateApplicationCommand> { newCommand }.GetUpdatedOrNewCommands([existingCommand]);
    }

    private static IEnumerable<TestCaseData> GetUpdatedSettings()
    {
        yield return Case("permissions added", new() { DefaultMemberPermissions = DiscordPermission.BanMembers }, new());
        yield return Case("permissions changed", new() { DefaultMemberPermissions = DiscordPermission.BanMembers }, new() { DefaultMemberPermissions = DiscordPermission.KickMembers });
        yield return Case("permissions removed", new() { DefaultMemberPermissions = null }, new() { DefaultMemberPermissions = DiscordPermission.KickMembers });
        yield return Case("everyone to administrators", new() { DefaultMemberPermissions = DiscordPermission.None }, new());
        yield return Case("administrators to everyone", new() { DefaultMemberPermissions = null }, new() { DefaultMemberPermissions = DiscordPermission.None });
        yield return Case("contexts added", new() { Contexts = Contexts(DiscordInteractionContextType.Guild) }, new());
        yield return Case("contexts changed", new() { Contexts = Contexts(DiscordInteractionContextType.Guild) }, new() { Contexts = [DiscordInteractionContextType.BotDm] });
        yield return Case("contexts removed", new() { Contexts = Contexts(null) }, new() { Contexts = [DiscordInteractionContextType.Guild] });
        yield return Case(
            "integration types changed",
            new() { IntegrationTypes = [DiscordApplicationIntegrationType.UserInstall] },
            new() { IntegrationTypes = [DiscordApplicationIntegrationType.GuildInstall] }
        );
        yield return Case("nsfw added", new() { IsNsfw = true }, new());
        yield return Case("nsfw removed", new() { IsNsfw = false }, new() { IsNsfw = true });
    }

    private static IEnumerable<TestCaseData> GetUnchangedSettings()
    {
        yield return Case("nothing set", new() { DefaultMemberPermissions = null, Contexts = Contexts(null), IsNsfw = false }, new());
        yield return Case("same permissions", new() { DefaultMemberPermissions = DiscordPermission.None }, new() { DefaultMemberPermissions = DiscordPermission.None });
        yield return Case(
            "contexts in another order",
            new() { Contexts = Contexts(DiscordInteractionContextType.Guild, DiscordInteractionContextType.BotDm) },
            new() { Contexts = [DiscordInteractionContextType.BotDm, DiscordInteractionContextType.Guild] }
        );
        yield return Case("contexts not sent", new(), new() { Contexts = [DiscordInteractionContextType.Guild] });
        yield return Case("default integration types", new(), new() { IntegrationTypes = [DiscordApplicationIntegrationType.GuildInstall] });
        yield return Case("same nsfw", new() { IsNsfw = true }, new() { IsNsfw = true });
    }

    private static Optional<IReadOnlyList<DiscordInteractionContextType>?> Contexts(params DiscordInteractionContextType[]? contexts)
    {
        return new Optional<IReadOnlyList<DiscordInteractionContextType>?>(contexts);
    }

    private static TestCaseData Case(string name, DiscordCreateApplicationCommand newSettings, DiscordApplicationCommandData existingSettings)
    {
        return new TestCaseData(newSettings, existingSettings).SetArgDisplayNames(name);
    }

    [Test]
    public void Should_detect_new_options_with_name()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Options = new List<DiscordApplicationCommandOptionData>
            {
                new()
                {
                    Name = NewCommands[0].Options!.FirstOrDefault()!.Name,
                    Description = NewCommands[0].Options!.FirstOrDefault()!.Description,
                    Choices = NewCommands[0].Options!.FirstOrDefault()!.Choices,
                    Type = NewCommands[0].Options!.FirstOrDefault()!.Type,
                    IsRequired = NewCommands[0].Options!.FirstOrDefault()!.IsRequired,
                    SubOptions = NewCommands[0].Options!.FirstOrDefault()!.SubOptions
                },
                new()
                {
                    Name = "test",
                    Description = "test"
                }
            }
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_options_with_desc()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Options = new List<DiscordApplicationCommandOptionData>
            {
                new()
                {
                    Name = NewCommands[0].Options!.FirstOrDefault()!.Name,
                    Description = NewCommands[0].Options!.FirstOrDefault()!.Description,
                    Choices = NewCommands[0].Options!.FirstOrDefault()!.Choices,
                    Type = NewCommands[0].Options!.FirstOrDefault()!.Type,
                    IsRequired = NewCommands[0].Options!.FirstOrDefault()!.IsRequired,
                    SubOptions = NewCommands[0].Options!.FirstOrDefault()!.SubOptions
                },
                new()
                {
                    Name = NewCommands[0].Options!.LastOrDefault()!.Name,
                    Description = "test"
                }
            }
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_options_with_IsRequired()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Options = new List<DiscordApplicationCommandOptionData>
            {
                new()
                {
                    Name = NewCommands[0].Options!.FirstOrDefault()!.Name,
                    Description = NewCommands[0].Options!.FirstOrDefault()!.Description,
                    Choices = NewCommands[0].Options!.FirstOrDefault()!.Choices,
                    Type = NewCommands[0].Options!.FirstOrDefault()!.Type,
                    IsRequired = NewCommands[0].Options!.FirstOrDefault()!.IsRequired,
                    SubOptions = NewCommands[0].Options!.FirstOrDefault()!.SubOptions
                },
                new()
                {
                    Name = NewCommands[0].Options!.LastOrDefault()!.Name,
                    Description = NewCommands[0].Options!.LastOrDefault()!.Description,
                    IsRequired = false
                }
            }
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_options_with_Type()
    {
        // Arrange
        NewCommands[0] = NewCommands[0] with
        {
            Options = new List<DiscordApplicationCommandOptionData>
            {
                new()
                {
                    Name = NewCommands[0].Options!.FirstOrDefault()!.Name,
                    Description = NewCommands[0].Options!.FirstOrDefault()!.Description,
                    Choices = NewCommands[0].Options!.FirstOrDefault()!.Choices,
                    Type = NewCommands[0].Options!.FirstOrDefault()!.Type,
                    IsRequired = NewCommands[0].Options!.FirstOrDefault()!.IsRequired,
                    SubOptions = NewCommands[0].Options!.FirstOrDefault()!.SubOptions
                },
                new()
                {
                    Name = NewCommands[0].Options!.LastOrDefault()!.Name,
                    Description = NewCommands[0].Options!.LastOrDefault()!.Description,
                    IsRequired = NewCommands[0].Options!.LastOrDefault()!.IsRequired,
                    Type = DiscordApplicationCommandOptionType.Role
                }
            }
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_options_with_new_choice_name()
    {
        // Arrange
        NewCommands[0].Options!.FirstOrDefault()!.Choices = new List<DiscordApplicationCommandOptionChoiceData>
        {
            new()
            {
                Name = "new choice"
            },
            new(),
            new(),
            new()
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_options_with_new_choice_value()
    {
        // Arrange
        NewCommands[0].Options!.FirstOrDefault()!.Choices = new List<DiscordApplicationCommandOptionChoiceData>
        {
            new()
            {
                Name = NewCommands[0].Options!.FirstOrDefault()!.Choices!.FirstOrDefault()!.Name,
                Value = "new value"
            },
            new(),
            new(),
            new()
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }

    [Test]
    public void Should_detect_new_options_with_new_channelType_value()
    {
        // Arrange
        NewCommands[0].Options!.FirstOrDefault()!.ChanelTypes = new List<DiscordChannelType>
        {
            DiscordChannelType.GuildText
        };

        // Act
        var result = NewCommands.GetUpdatedOrNewCommands(ExistingCommands.Select(x => new DiscordApplicationCommand(x)).ToList());

        // Assert
        result.ShouldNotBeNull();
        result.ShouldNotBeEmpty();
    }
}