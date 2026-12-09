using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The name of the field to use for filtering.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameSlotTypeFilter>))]
public sealed class NameSlotTypeFilter : OpenStringEnum<NameSlotTypeFilter>
{
    private NameSlotTypeFilter(string value) : base(value)
    {
    }

    public static readonly NameSlotTypeFilter SlotTypeName = new("SlotTypeName");

    public static readonly NameSlotTypeFilter ExternalSourceType = new("ExternalSourceType");

    public TResult Match<TResult>(Func<TResult> onSlotTypeName,
        Func<TResult> onExternalSourceType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SlotTypeName => onSlotTypeName(),
            _ when this == ExternalSourceType => onExternalSourceType(),
            _ => otherwise(Value)
        };

    public void Match(Action onSlotTypeName, Action onExternalSourceType, Action<string> otherwise)
    {
        if (this == SlotTypeName) onSlotTypeName();
        else if (this == ExternalSourceType) onExternalSourceType();
        else otherwise(Value);
    }
}
