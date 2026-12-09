using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The slot resolution strategy that Amazon Lex uses to determine the value of the slot. For more information, see PutSlotType.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueSelectionStrategyPutSlotTypeResponse>))]
public sealed class ValueSelectionStrategyPutSlotTypeResponse : OpenStringEnum<ValueSelectionStrategyPutSlotTypeResponse>
{
    private ValueSelectionStrategyPutSlotTypeResponse(string value) : base(value)
    {
    }

    public static readonly ValueSelectionStrategyPutSlotTypeResponse OriginalValue = new("ORIGINAL_VALUE");

    public static readonly ValueSelectionStrategyPutSlotTypeResponse TopResolution = new("TOP_RESOLUTION");

    public TResult Match<TResult>(Func<TResult> onOriginalValue,
        Func<TResult> onTopResolution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OriginalValue => onOriginalValue(),
            _ when this == TopResolution => onTopResolution(),
            _ => otherwise(Value)
        };

    public void Match(Action onOriginalValue, Action onTopResolution, Action<string> otherwise)
    {
        if (this == OriginalValue) onOriginalValue();
        else if (this == TopResolution) onTopResolution();
        else otherwise(Value);
    }
}
