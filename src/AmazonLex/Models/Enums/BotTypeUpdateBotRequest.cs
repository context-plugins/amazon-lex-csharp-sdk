using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The type of the bot to be updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotTypeUpdateBotRequest>))]
public sealed class BotTypeUpdateBotRequest : OpenStringEnum<BotTypeUpdateBotRequest>
{
    private BotTypeUpdateBotRequest(string value) : base(value)
    {
    }

    public static readonly BotTypeUpdateBotRequest Bot = new("Bot");

    public static readonly BotTypeUpdateBotRequest BotNetwork = new("BotNetwork");

    public TResult Match<TResult>(Func<TResult> onBot, Func<TResult> onBotNetwork, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bot => onBot(),
            _ when this == BotNetwork => onBotNetwork(),
            _ => otherwise(Value)
        };

    public void Match(Action onBot, Action onBotNetwork, Action<string> otherwise)
    {
        if (this == Bot) onBot();
        else if (this == BotNetwork) onBotNetwork();
        else otherwise(Value);
    }
}
