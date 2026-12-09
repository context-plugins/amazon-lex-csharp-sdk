using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The order to sort the list. You can choose ascending or descending.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderVariantLynlda>))]
public sealed class OrderVariantLynlda : OpenStringEnum<OrderVariantLynlda>
{
    private OrderVariantLynlda(string value) : base(value)
    {
    }

    public static readonly OrderVariantLynlda Ascending = new("Ascending");

    public static readonly OrderVariantLynlda Descending = new("Descending");

    public TResult Match<TResult>(Func<TResult> onAscending,
        Func<TResult> onDescending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ascending => onAscending(),
            _ when this == Descending => onDescending(),
            _ => otherwise(Value)
        };

    public void Match(Action onAscending, Action onDescending, Action<string> otherwise)
    {
        if (this == Ascending) onAscending();
        else if (this == Descending) onDescending();
        else otherwise(Value);
    }
}
