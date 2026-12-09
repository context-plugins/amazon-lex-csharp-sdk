using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The type of the bot that was described.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotTypeDescribeBotResponse>))]
public sealed class BotTypeDescribeBotResponse : OpenStringEnum<BotTypeDescribeBotResponse>
{
    private BotTypeDescribeBotResponse(string value) : base(value)
    {
    }

    public static readonly BotTypeDescribeBotResponse Bot = new("Bot");

    public static readonly BotTypeDescribeBotResponse BotNetwork = new("BotNetwork");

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
