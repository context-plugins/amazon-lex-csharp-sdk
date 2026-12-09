using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The category by which the utterance analytics were grouped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAnalyticsUtteranceGroupByKey>))]
public sealed class NameAnalyticsUtteranceGroupByKey : OpenStringEnum<NameAnalyticsUtteranceGroupByKey>
{
    private NameAnalyticsUtteranceGroupByKey(string value) : base(value)
    {
    }

    public static readonly NameAnalyticsUtteranceGroupByKey UtteranceText = new("UtteranceText");

    public static readonly NameAnalyticsUtteranceGroupByKey UtteranceState = new("UtteranceState");

    public TResult Match<TResult>(Func<TResult> onUtteranceText,
        Func<TResult> onUtteranceState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UtteranceText => onUtteranceText(),
            _ when this == UtteranceState => onUtteranceState(),
            _ => otherwise(Value)
        };

    public void Match(Action onUtteranceText, Action onUtteranceState, Action<string> otherwise)
    {
        if (this == UtteranceText) onUtteranceText();
        else if (this == UtteranceState) onUtteranceState();
        else otherwise(Value);
    }
}
