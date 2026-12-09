using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The status of the bot. When the status is Creating the bot locale is being configured. When the status is Building Amazon Lex is building the bot for testing and use. If the status of the bot is ReadyExpressTesting, you can test the bot using the exact utterances specified in the bots' intents. When the bot is ready for full testing or to run, the status is Built. If there was a problem with building the bot, the status is Failed. If the bot was saved but not built, the status is NotBuilt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotLocaleStatusCreateBotLocaleResponse>))]
public sealed class BotLocaleStatusCreateBotLocaleResponse : OpenStringEnum<BotLocaleStatusCreateBotLocaleResponse>
{
    private BotLocaleStatusCreateBotLocaleResponse(string value) : base(value)
    {
    }

    public static readonly BotLocaleStatusCreateBotLocaleResponse Creating = new("Creating");

    public static readonly BotLocaleStatusCreateBotLocaleResponse Building = new("Building");

    public static readonly BotLocaleStatusCreateBotLocaleResponse Built = new("Built");

    public static readonly BotLocaleStatusCreateBotLocaleResponse ReadyExpressTesting = new("ReadyExpressTesting");

    public static readonly BotLocaleStatusCreateBotLocaleResponse Failed = new("Failed");

    public static readonly BotLocaleStatusCreateBotLocaleResponse Deleting = new("Deleting");

    public static readonly BotLocaleStatusCreateBotLocaleResponse NotBuilt = new("NotBuilt");

    public static readonly BotLocaleStatusCreateBotLocaleResponse Importing = new("Importing");

    public static readonly BotLocaleStatusCreateBotLocaleResponse Processing = new("Processing");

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
