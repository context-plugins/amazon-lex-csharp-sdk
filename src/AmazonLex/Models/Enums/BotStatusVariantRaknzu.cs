using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// Shows the current status of the bot. The bot is first in the Creating status. Once the bot is read for use, it changes to the Available status. After the bot is created, you can use the DRAFT version of the bot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotStatusVariantRaknzu>))]
public sealed class BotStatusVariantRaknzu : OpenStringEnum<BotStatusVariantRaknzu>
{
    private BotStatusVariantRaknzu(string value) : base(value)
    {
    }

    public static readonly BotStatusVariantRaknzu Creating = new("Creating");

    public static readonly BotStatusVariantRaknzu Available = new("Available");

    public static readonly BotStatusVariantRaknzu Inactive = new("Inactive");

    public static readonly BotStatusVariantRaknzu Deleting = new("Deleting");

    public static readonly BotStatusVariantRaknzu Failed = new("Failed");

    public static readonly BotStatusVariantRaknzu Versioning = new("Versioning");

    public static readonly BotStatusVariantRaknzu Importing = new("Importing");

    public static readonly BotStatusVariantRaknzu Updating = new("Updating");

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
