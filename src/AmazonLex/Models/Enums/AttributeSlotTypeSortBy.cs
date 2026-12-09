using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The attribute to use to sort the list of slot types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeSlotTypeSortBy>))]
public sealed class AttributeSlotTypeSortBy : OpenStringEnum<AttributeSlotTypeSortBy>
{
    private AttributeSlotTypeSortBy(string value) : base(value)
    {
    }

    public static readonly AttributeSlotTypeSortBy SlotTypeName = new("SlotTypeName");

    public static readonly AttributeSlotTypeSortBy LastUpdatedDateTime = new("LastUpdatedDateTime");

    public TResult Match<TResult>(Func<TResult> onSlotTypeName,
        Func<TResult> onLastUpdatedDateTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SlotTypeName => onSlotTypeName(),
            _ when this == LastUpdatedDateTime => onLastUpdatedDateTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onSlotTypeName, Action onLastUpdatedDateTime, Action<string> otherwise)
    {
        if (this == SlotTypeName) onSlotTypeName();
        else if (this == LastUpdatedDateTime) onLastUpdatedDateTime();
        else otherwise(Value);
    }
}
