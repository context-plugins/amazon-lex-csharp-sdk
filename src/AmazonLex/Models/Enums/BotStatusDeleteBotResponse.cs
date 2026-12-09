using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The current status of the bot. The status is Deleting while the bot and its associated resources are being deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotStatusDeleteBotResponse>))]
public sealed class BotStatusDeleteBotResponse : OpenStringEnum<BotStatusDeleteBotResponse>
{
    private BotStatusDeleteBotResponse(string value) : base(value)
    {
    }

    public static readonly BotStatusDeleteBotResponse Creating = new("Creating");

    public static readonly BotStatusDeleteBotResponse Available = new("Available");

    public static readonly BotStatusDeleteBotResponse Inactive = new("Inactive");

    public static readonly BotStatusDeleteBotResponse Deleting = new("Deleting");

    public static readonly BotStatusDeleteBotResponse Failed = new("Failed");

    public static readonly BotStatusDeleteBotResponse Versioning = new("Versioning");

    public static readonly BotStatusDeleteBotResponse Importing = new("Importing");

    public static readonly BotStatusDeleteBotResponse Updating = new("Updating");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onInactive,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onVersioning,
        Func<TResult> onImporting,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == Inactive => onInactive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Versioning => onVersioning(),
            _ when this == Importing => onImporting(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onInactive,
        Action onDeleting,
        Action onFailed,
        Action onVersioning,
        Action onImporting,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == Inactive) onInactive();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Versioning) onVersioning();
        else if (this == Importing) onImporting();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
