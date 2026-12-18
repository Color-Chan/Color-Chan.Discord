#pragma warning disable 1998
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Attributes;
using Color_Chan.Discord.Commands.MessageBuilders;
using Color_Chan.Discord.Commands.MessageBuilders.Components;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Modals.ModalModules;

/// <summary>
///     The modal module for the survey modal, which shows the select, radio group and checkbox components.
/// </summary>
public class SurveyModal : ModalInteractionModule
{
    /// <summary>
    ///     The custom id of the survey modal.
    /// </summary>
    public const string SurveyModalId = "survey";

    private const string LanguageId = "survey_language";
    private const string RolesId = "survey_roles";
    private const string ExperienceId = "survey_experience";
    private const string TopicsId = "survey_topics";
    private const string NewsletterId = "survey_newsletter";

    /// <summary>
    ///     Builds the survey modal.
    /// </summary>
    /// <returns>
    ///     The response that opens the modal.
    /// </returns>
    public static IDiscordInteractionResponse Build()
    {
        var language = new StringSelectComponentBuilder()
            .WithCustomId(LanguageId)
            .WithPlaceholder("Pick a language")
            .AddOption(new SelectOptionBuilder().WithLabel("C#").WithValue("csharp").WithDefault(true))
            .AddOption(new SelectOptionBuilder().WithLabel("F#").WithValue("fsharp"))
            .AddOption(new SelectOptionBuilder().WithLabel("Visual Basic").WithValue("vb"))
            .Build();

        var roles = new RoleSelectComponentBuilder()
            .WithCustomId(RolesId)
            .WithMinValues(0)
            .WithMaxValues(3)
            .WithRequired(false)
            .Build();

        var experience = new RadioGroupComponentBuilder()
            .WithCustomId(ExperienceId)
            .AddOption(new GroupOptionBuilder().WithLabel("Beginner").WithValue("beginner"))
            .AddOption(new GroupOptionBuilder().WithLabel("Intermediate").WithValue("intermediate").WithDefault(true))
            .AddOption(new GroupOptionBuilder().WithLabel("Expert").WithValue("expert"))
            .Build();

        var topics = new CheckboxGroupComponentBuilder()
            .WithCustomId(TopicsId)
            .AddOption(new GroupOptionBuilder().WithLabel("Releases").WithValue("releases"))
            .AddOption(new GroupOptionBuilder().WithLabel("Events").WithValue("events"))
            .AddOption(new GroupOptionBuilder().WithLabel("Tips").WithValue("tips").WithDescription("Short tips and tricks"))
            .WithMinValues(0)
            .WithRequired(false)
            .Build();

        var newsletter = new CheckboxComponentBuilder()
            .WithCustomId(NewsletterId)
            .WithDefault(true)
            .Build();

        return new ModalBuilder()
            .WithCustomId(SurveyModalId)
            .WithTitle("Survey")
            .WithComponent(new LabelComponentBuilder().WithLabel("Favorite language").WithComponent(language).Build())
            .WithComponent(new LabelComponentBuilder().WithLabel("Roles you want").WithDescription("Up to 3 roles").WithComponent(roles).Build())
            .WithComponent(new LabelComponentBuilder().WithLabel("Experience").WithComponent(experience).Build())
            .WithComponent(new LabelComponentBuilder().WithLabel("Topics").WithComponent(topics).Build())
            .WithComponent(new LabelComponentBuilder().WithLabel("Subscribe to the newsletter").WithComponent(newsletter).Build())
            .Build();
    }

    /// <summary>
    ///     Handles the submitted survey modal, by replying with the submitted answers.
    /// </summary>
    [Modal(SurveyModalId)]
    public async Task<Result<IDiscordInteractionResponse>> SurveyAsync()
    {
        var language = Context.GetStringSelectValues(LanguageId);
        var roleIds = Context.GetRoleSelectValues(RolesId);
        var experience = Context.GetRadioGroupValue(ExperienceId);
        var topics = Context.GetCheckboxGroupValues(TopicsId);
        var newsletter = Context.GetCheckboxValue(NewsletterId);

        var content = new StringBuilder()
            .AppendLine($"Language: {string.Join(", ", language ?? [])}")
            .AppendLine($"Roles: {string.Join(", ", (roleIds ?? []).Select(roleId => $"<@&{roleId}>"))}")
            .AppendLine($"Experience: {experience ?? "none"}")
            .AppendLine($"Topics: {string.Join(", ", topics ?? [])}")
            .AppendLine($"Newsletter: {(newsletter == true ? "yes" : "no")}");

        var response = new InteractionResponseBuilder()
            .WithContent(content.ToString())
            .MakePrivate()
            .Build();

        return FromSuccess(response);
    }
}