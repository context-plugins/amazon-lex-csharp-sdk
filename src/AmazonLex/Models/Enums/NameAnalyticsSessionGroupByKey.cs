using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The category by which the session analytics were grouped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAnalyticsSessionGroupByKey>))]
public sealed class NameAnalyticsSessionGroupByKey : OpenStringEnum<NameAnalyticsSessionGroupByKey>
{
    private NameAnalyticsSessionGroupByKey(string value) : base(value)
    {
    }

    public static readonly NameAnalyticsSessionGroupByKey ConversationEndState = new("ConversationEndState");

    public static readonly NameAnalyticsSessionGroupByKey LocaleId = new("LocaleId");

    public TResult Match<TResult>(Func<TResult> onConversationEndState,
        Func<TResult> onLocaleId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConversationEndState => onConversationEndState(),
            _ when this == LocaleId => onLocaleId(),
            _ => otherwise(Value)
        };

    public void Match(Action onConversationEndState, Action onLocaleId, Action<string> otherwise)
    {
        if (this == ConversationEndState) onConversationEndState();
        else if (this == LocaleId) onLocaleId();
        else otherwise(Value);
    }
}
