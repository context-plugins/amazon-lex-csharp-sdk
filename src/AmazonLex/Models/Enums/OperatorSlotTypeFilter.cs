using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The operator to use for the filter. Specify EQ when the ListSlotTypes operation should return only aliases that equal the specified value. Specify CO when the ListSlotTypes operation should return aliases that contain the specified value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorSlotTypeFilter>))]
public sealed class OperatorSlotTypeFilter : OpenStringEnum<OperatorSlotTypeFilter>
{
    private OperatorSlotTypeFilter(string value) : base(value)
    {
    }

    public static readonly OperatorSlotTypeFilter Co = new("CO");

    public static readonly OperatorSlotTypeFilter Eq = new("EQ");

    public TResult Match<TResult>(Func<TResult> onCo, Func<TResult> onEq, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Co => onCo(),
            _ when this == Eq => onEq(),
            _ => otherwise(Value)
        };

    public void Match(Action onCo, Action onEq, Action<string> otherwise)
    {
        if (this == Co) onCo();
        else if (this == Eq) onEq();
        else otherwise(Value);
    }
}
