using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The current status of the bot. When the status is Available, the bot version is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotStatusDescribeBotVersionResponse>))]
public sealed class BotStatusDescribeBotVersionResponse : OpenStringEnum<BotStatusDescribeBotVersionResponse>
{
    private BotStatusDescribeBotVersionResponse(string value) : base(value)
    {
    }

    public static readonly BotStatusDescribeBotVersionResponse Creating = new("Creating");

    public static readonly BotStatusDescribeBotVersionResponse Available = new("Available");

    public static readonly BotStatusDescribeBotVersionResponse Inactive = new("Inactive");

    public static readonly BotStatusDescribeBotVersionResponse Deleting = new("Deleting");

    public static readonly BotStatusDescribeBotVersionResponse Failed = new("Failed");

    public static readonly BotStatusDescribeBotVersionResponse Versioning = new("Versioning");

    public static readonly BotStatusDescribeBotVersionResponse Importing = new("Importing");

    public static readonly BotStatusDescribeBotVersionResponse Updating = new("Updating");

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
