using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The current status of the alias. The status is Deleting while the alias is in the process of being deleted. Once the alias is deleted, it will no longer appear in the list of aliases returned by the ListBotAliases operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotAliasStatusDeleteBotAliasResponse>))]
public sealed class BotAliasStatusDeleteBotAliasResponse : OpenStringEnum<BotAliasStatusDeleteBotAliasResponse>
{
    private BotAliasStatusDeleteBotAliasResponse(string value) : base(value)
    {
    }

    public static readonly BotAliasStatusDeleteBotAliasResponse Creating = new("Creating");

    public static readonly BotAliasStatusDeleteBotAliasResponse Available = new("Available");

    public static readonly BotAliasStatusDeleteBotAliasResponse Deleting = new("Deleting");

    public static readonly BotAliasStatusDeleteBotAliasResponse Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
