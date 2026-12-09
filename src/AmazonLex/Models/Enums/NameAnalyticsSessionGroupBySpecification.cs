using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// Specifies whether to group the session by their end state or their locale.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAnalyticsSessionGroupBySpecification>))]
public sealed class NameAnalyticsSessionGroupBySpecification : OpenStringEnum<NameAnalyticsSessionGroupBySpecification>
{
    private NameAnalyticsSessionGroupBySpecification(string value) : base(value)
    {
    }

    public static readonly NameAnalyticsSessionGroupBySpecification ConversationEndState = new("ConversationEndState");

    public static readonly NameAnalyticsSessionGroupBySpecification LocaleId = new("LocaleId");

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
