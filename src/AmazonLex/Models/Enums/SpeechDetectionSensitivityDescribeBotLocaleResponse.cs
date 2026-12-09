using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The sensitivity level for voice activity detection (VAD) configured for the bot locale.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpeechDetectionSensitivityDescribeBotLocaleResponse>))]
public sealed class SpeechDetectionSensitivityDescribeBotLocaleResponse : OpenStringEnum<SpeechDetectionSensitivityDescribeBotLocaleResponse>
{
    private SpeechDetectionSensitivityDescribeBotLocaleResponse(string value) : base(value)
    {
    }

    public static readonly SpeechDetectionSensitivityDescribeBotLocaleResponse Default = new("Default");

    public static readonly SpeechDetectionSensitivityDescribeBotLocaleResponse HighNoiseTolerance = new(
        "HighNoiseTolerance");

    public static readonly SpeechDetectionSensitivityDescribeBotLocaleResponse MaximumNoiseTolerance = new(
        "MaximumNoiseTolerance");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onHighNoiseTolerance,
        Func<TResult> onMaximumNoiseTolerance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == HighNoiseTolerance => onHighNoiseTolerance(),
            _ when this == MaximumNoiseTolerance => onMaximumNoiseTolerance(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault,
        Action onHighNoiseTolerance,
        Action onMaximumNoiseTolerance,
        Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == HighNoiseTolerance) onHighNoiseTolerance();
        else if (this == MaximumNoiseTolerance) onMaximumNoiseTolerance();
        else otherwise(Value);
    }
}
