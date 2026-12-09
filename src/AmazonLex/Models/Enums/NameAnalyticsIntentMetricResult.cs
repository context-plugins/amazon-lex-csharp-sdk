using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The metric that you requested. See Key definitions for more details about these metrics. Count – The number of times the intent was invoked. Success – The number of times the intent succeeded. Failure – The number of times the intent failed. Switched – The number of times there was a switch to a different intent. Dropped – The number of times the user dropped the intent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAnalyticsIntentMetricResult>))]
public sealed class NameAnalyticsIntentMetricResult : OpenStringEnum<NameAnalyticsIntentMetricResult>
{
    private NameAnalyticsIntentMetricResult(string value) : base(value)
    {
    }

    public static readonly NameAnalyticsIntentMetricResult Count = new("Count");

    public static readonly NameAnalyticsIntentMetricResult Success = new("Success");

    public static readonly NameAnalyticsIntentMetricResult Failure = new("Failure");

    public static readonly NameAnalyticsIntentMetricResult Switched = new("Switched");

    public static readonly NameAnalyticsIntentMetricResult Dropped = new("Dropped");

    public TResult Match<TResult>(Func<TResult> onCount,
        Func<TResult> onSuccess,
        Func<TResult> onFailure,
        Func<TResult> onSwitched,
        Func<TResult> onDropped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Count => onCount(),
            _ when this == Success => onSuccess(),
            _ when this == Failure => onFailure(),
            _ when this == Switched => onSwitched(),
            _ when this == Dropped => onDropped(),
            _ => otherwise(Value)
        };

    public void Match(Action onCount,
        Action onSuccess,
        Action onFailure,
        Action onSwitched,
        Action onDropped,
        Action<string> otherwise)
    {
        if (this == Count) onCount();
        else if (this == Success) onSuccess();
        else if (this == Failure) onFailure();
        else if (this == Switched) onSwitched();
        else if (this == Dropped) onDropped();
        else otherwise(Value);
    }
}
