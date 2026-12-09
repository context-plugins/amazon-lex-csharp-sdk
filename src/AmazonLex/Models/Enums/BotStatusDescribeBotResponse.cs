using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The current status of the bot. When the status is Available the bot is ready to be used in conversations with users.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotStatusDescribeBotResponse>))]
public sealed class BotStatusDescribeBotResponse : OpenStringEnum<BotStatusDescribeBotResponse>
{
    private BotStatusDescribeBotResponse(string value) : base(value)
    {
    }

    public static readonly BotStatusDescribeBotResponse Creating = new("Creating");

    public static readonly BotStatusDescribeBotResponse Available = new("Available");

    public static readonly BotStatusDescribeBotResponse Inactive = new("Inactive");

    public static readonly BotStatusDescribeBotResponse Deleting = new("Deleting");

    public static readonly BotStatusDescribeBotResponse Failed = new("Failed");

    public static readonly BotStatusDescribeBotResponse Versioning = new("Versioning");

    public static readonly BotStatusDescribeBotResponse Importing = new("Importing");

    public static readonly BotStatusDescribeBotResponse Updating = new("Updating");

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
