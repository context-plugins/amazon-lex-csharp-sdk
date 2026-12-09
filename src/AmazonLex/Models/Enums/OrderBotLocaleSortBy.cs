using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// Specifies whether to sort the bot locales in ascending or descending order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderBotLocaleSortBy>))]
public sealed class OrderBotLocaleSortBy : OpenStringEnum<OrderBotLocaleSortBy>
{
    private OrderBotLocaleSortBy(string value) : base(value)
    {
    }

    public static readonly OrderBotLocaleSortBy Ascending = new("Ascending");

    public static readonly OrderBotLocaleSortBy Descending = new("Descending");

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
