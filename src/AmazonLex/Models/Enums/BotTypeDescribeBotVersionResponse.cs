using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The type of the bot in the version that was described.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotTypeDescribeBotVersionResponse>))]
public sealed class BotTypeDescribeBotVersionResponse : OpenStringEnum<BotTypeDescribeBotVersionResponse>
{
    private BotTypeDescribeBotVersionResponse(string value) : base(value)
    {
    }

    public static readonly BotTypeDescribeBotVersionResponse Bot = new("Bot");

    public static readonly BotTypeDescribeBotVersionResponse BotNetwork = new("BotNetwork");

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
