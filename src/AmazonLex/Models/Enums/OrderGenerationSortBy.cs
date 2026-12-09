using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The order by which to sort the generation request information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderGenerationSortBy>))]
public sealed class OrderGenerationSortBy : OpenStringEnum<OrderGenerationSortBy>
{
    private OrderGenerationSortBy(string value) : base(value)
    {
    }

    public static readonly OrderGenerationSortBy Ascending = new("Ascending");

    public static readonly OrderGenerationSortBy Descending = new("Descending");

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
