using System;
using System.Reflection;
using System.Threading.Tasks;
using Color_Chan.Discord.Commands.Modules;
using Color_Chan.Discord.Core.Common.Models.Interaction;
using Color_Chan.Discord.Core.Results;

namespace Color_Chan.Discord.Commands.Services.Implementations.Builders;

/// <summary>
///     The rules every interaction type uses to discover its modules and methods.
/// </summary>
internal static class InteractionModuleReflection
{
    /// <summary>
    ///     Checks whether <paramref name="typeInfo" /> is a module of type <typeparamref name="TModule" /> that can be
    ///     created: not abstract and not an open generic type.
    /// </summary>
    /// <param name="typeInfo">The type to check.</param>
    /// <typeparam name="TModule">The module interface of the interaction type.</typeparam>
    /// <returns>Whether <paramref name="typeInfo" /> is a valid module.</returns>
    public static bool IsValidModule<TModule>(TypeInfo typeInfo) where TModule : IInteractionModule
    {
        return typeof(TModule).IsAssignableFrom(typeInfo) && !typeInfo.IsAbstract && !typeInfo.ContainsGenericParameters;
    }

    /// <summary>
    ///     Checks whether <paramref name="methodInfo" /> is an interaction method: it has a
    ///     <typeparamref name="TAttribute" />, returns <see cref="Task{TResult}" /> of <see cref="Result{T}" /> of
    ///     <see cref="IDiscordInteractionResponse" />, and is neither static nor generic.
    /// </summary>
    /// <param name="methodInfo">The method to check.</param>
    /// <typeparam name="TAttribute">The attribute that marks the methods of the interaction type.</typeparam>
    /// <returns>Whether <paramref name="methodInfo" /> is a valid interaction method.</returns>
    public static bool IsValidInteractionMethod<TAttribute>(MethodInfo methodInfo) where TAttribute : Attribute
    {
        return methodInfo.IsDefined(typeof(TAttribute))
               && methodInfo.ReturnType == typeof(Task<Result<IDiscordInteractionResponse>>)
               && !methodInfo.IsStatic
               && !methodInfo.IsGenericMethod;
    }
}
