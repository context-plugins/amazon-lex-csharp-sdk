using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// When you send a request to create or update a bot, Amazon Lex sets the status response element to Creating. After Amazon Lex builds the bot, it sets status to Available. If Amazon Lex can't build the bot, it sets status to Failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotStatusCreateBotVersionResponse>))]
public sealed class BotStatusCreateBotVersionResponse : OpenStringEnum<BotStatusCreateBotVersionResponse>
{
    private BotStatusCreateBotVersionResponse(string value) : base(value)
    {
    }

    public static readonly BotStatusCreateBotVersionResponse Creating = new("Creating");

    public static readonly BotStatusCreateBotVersionResponse Available = new("Available");

    public static readonly BotStatusCreateBotVersionResponse Inactive = new("Inactive");

    public static readonly BotStatusCreateBotVersionResponse Deleting = new("Deleting");

    public static readonly BotStatusCreateBotVersionResponse Failed = new("Failed");

    public static readonly BotStatusCreateBotVersionResponse Versioning = new("Versioning");

    public static readonly BotStatusCreateBotVersionResponse Importing = new("Importing");

    public static readonly BotStatusCreateBotVersionResponse Updating = new("Updating");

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
