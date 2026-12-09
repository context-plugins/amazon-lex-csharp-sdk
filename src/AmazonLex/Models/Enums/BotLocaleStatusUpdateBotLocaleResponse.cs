using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The current status of the locale. When the bot status is Built the locale is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotLocaleStatusUpdateBotLocaleResponse>))]
public sealed class BotLocaleStatusUpdateBotLocaleResponse : OpenStringEnum<BotLocaleStatusUpdateBotLocaleResponse>
{
    private BotLocaleStatusUpdateBotLocaleResponse(string value) : base(value)
    {
    }

    public static readonly BotLocaleStatusUpdateBotLocaleResponse Creating = new("Creating");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse Building = new("Building");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse Built = new("Built");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse ReadyExpressTesting = new("ReadyExpressTesting");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse Failed = new("Failed");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse Deleting = new("Deleting");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse NotBuilt = new("NotBuilt");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse Importing = new("Importing");

    public static readonly BotLocaleStatusUpdateBotLocaleResponse Processing = new("Processing");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onBuilding,
        Func<TResult> onBuilt,
        Func<TResult> onReadyExpressTesting,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<TResult> onNotBuilt,
        Func<TResult> onImporting,
        Func<TResult> onProcessing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Building => onBuilding(),
            _ when this == Built => onBuilt(),
            _ when this == ReadyExpressTesting => onReadyExpressTesting(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == NotBuilt => onNotBuilt(),
            _ when this == Importing => onImporting(),
            _ when this == Processing => onProcessing(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onBuilding,
        Action onBuilt,
        Action onReadyExpressTesting,
        Action onFailed,
        Action onDeleting,
        Action onNotBuilt,
        Action onImporting,
        Action onProcessing,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Building) onBuilding();
        else if (this == Built) onBuilt();
        else if (this == ReadyExpressTesting) onReadyExpressTesting();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else if (this == NotBuilt) onNotBuilt();
        else if (this == Importing) onImporting();
        else if (this == Processing) onProcessing();
        else otherwise(Value);
    }
}
