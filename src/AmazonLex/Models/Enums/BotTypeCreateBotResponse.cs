using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The type of a bot that was created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BotTypeCreateBotResponse>))]
public sealed class BotTypeCreateBotResponse : OpenStringEnum<BotTypeCreateBotResponse>
{
    private BotTypeCreateBotResponse(string value) : base(value)
    {
    }

    public static readonly BotTypeCreateBotResponse Bot = new("Bot");

    public static readonly BotTypeCreateBotResponse BotNetwork = new("BotNetwork");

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
