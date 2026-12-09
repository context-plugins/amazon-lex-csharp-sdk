using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The category by which to filter the intents. The descriptions for each option are as follows: BotAlias – The name of the bot alias. BotVersion – The version of the bot. LocaleId – The locale of the bot. Modality – The modality of the session with the bot (audio, DTMF, or text). Channel – The channel that the bot is integrated with. SessionId – The identifier of the session with the bot. OriginatingRequestId – The identifier of the first request in a session. IntentName – The name of the intent. IntentEndState – The final state of the intent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAnalyticsIntentFilter>))]
public sealed class NameAnalyticsIntentFilter : OpenStringEnum<NameAnalyticsIntentFilter>
{
    private NameAnalyticsIntentFilter(string value) : base(value)
    {
    }

    public static readonly NameAnalyticsIntentFilter BotAliasId = new("BotAliasId");

    public static readonly NameAnalyticsIntentFilter BotVersion = new("BotVersion");

    public static readonly NameAnalyticsIntentFilter LocaleId = new("LocaleId");

    public static readonly NameAnalyticsIntentFilter Modality = new("Modality");

    public static readonly NameAnalyticsIntentFilter Channel = new("Channel");

    public static readonly NameAnalyticsIntentFilter SessionId = new("SessionId");

    public static readonly NameAnalyticsIntentFilter OriginatingRequestId = new("OriginatingRequestId");

    public static readonly NameAnalyticsIntentFilter IntentName = new("IntentName");

    public static readonly NameAnalyticsIntentFilter IntentEndState = new("IntentEndState");

    public TResult Match<TResult>(Func<TResult> onBotAliasId,
        Func<TResult> onBotVersion,
        Func<TResult> onLocaleId,
        Func<TResult> onModality,
        Func<TResult> onChannel,
        Func<TResult> onSessionId,
        Func<TResult> onOriginatingRequestId,
        Func<TResult> onIntentName,
        Func<TResult> onIntentEndState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BotAliasId => onBotAliasId(),
            _ when this == BotVersion => onBotVersion(),
            _ when this == LocaleId => onLocaleId(),
            _ when this == Modality => onModality(),
            _ when this == Channel => onChannel(),
            _ when this == SessionId => onSessionId(),
            _ when this == OriginatingRequestId => onOriginatingRequestId(),
            _ when this == IntentName => onIntentName(),
            _ when this == IntentEndState => onIntentEndState(),
            _ => otherwise(Value)
        };

    public void Match(Action onBotAliasId,
        Action onBotVersion,
        Action onLocaleId,
        Action onModality,
        Action onChannel,
        Action onSessionId,
        Action onOriginatingRequestId,
        Action onIntentName,
        Action onIntentEndState,
        Action<string> otherwise)
    {
        if (this == BotAliasId) onBotAliasId();
        else if (this == BotVersion) onBotVersion();
        else if (this == LocaleId) onLocaleId();
        else if (this == Modality) onModality();
        else if (this == Channel) onChannel();
        else if (this == SessionId) onSessionId();
        else if (this == OriginatingRequestId) onOriginatingRequestId();
        else if (this == IntentName) onIntentName();
        else if (this == IntentEndState) onIntentEndState();
        else otherwise(Value);
    }
}
