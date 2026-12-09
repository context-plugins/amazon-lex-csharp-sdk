using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The name of the field to use for filtering. The allowed names are IntentId and SlotTypeId.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAssociatedTranscriptFilter>))]
public sealed class NameAssociatedTranscriptFilter : OpenStringEnum<NameAssociatedTranscriptFilter>
{
    private NameAssociatedTranscriptFilter(string value) : base(value)
    {
    }

    public static readonly NameAssociatedTranscriptFilter IntentId = new("IntentId");

    public static readonly NameAssociatedTranscriptFilter SlotTypeId = new("SlotTypeId");

    public TResult Match<TResult>(Func<TResult> onIntentId,
        Func<TResult> onSlotTypeId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IntentId => onIntentId(),
            _ when this == SlotTypeId => onSlotTypeId(),
            _ => otherwise(Value)
        };

    public void Match(Action onIntentId, Action onSlotTypeId, Action<string> otherwise)
    {
        if (this == IntentId) onIntentId();
        else if (this == SlotTypeId) onSlotTypeId();
        else otherwise(Value);
    }
}
