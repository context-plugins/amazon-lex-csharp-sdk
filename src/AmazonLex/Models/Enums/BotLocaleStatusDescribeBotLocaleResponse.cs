using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The status of the bot. If the status is Failed, the reasons for the failure are listed in the failureReasons field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotLocaleStatusDescribeBotLocaleResponse>))]
public sealed class BotLocaleStatusDescribeBotLocaleResponse : OpenStringEnum<BotLocaleStatusDescribeBotLocaleResponse>
{
    private BotLocaleStatusDescribeBotLocaleResponse(string value) : base(value)
    {
    }

    public static readonly BotLocaleStatusDescribeBotLocaleResponse Creating = new("Creating");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse Building = new("Building");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse Built = new("Built");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse ReadyExpressTesting = new("ReadyExpressTesting");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse Failed = new("Failed");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse Deleting = new("Deleting");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse NotBuilt = new("NotBuilt");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse Importing = new("Importing");

    public static readonly BotLocaleStatusDescribeBotLocaleResponse Processing = new("Processing");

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
