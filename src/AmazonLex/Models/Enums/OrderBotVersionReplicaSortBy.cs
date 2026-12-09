using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The order of the sort category for the version replicated bots.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderBotVersionReplicaSortBy>))]
public sealed class OrderBotVersionReplicaSortBy : OpenStringEnum<OrderBotVersionReplicaSortBy>
{
    private OrderBotVersionReplicaSortBy(string value) : base(value)
    {
    }

    public static readonly OrderBotVersionReplicaSortBy Ascending = new("Ascending");

    public static readonly OrderBotVersionReplicaSortBy Descending = new("Descending");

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
