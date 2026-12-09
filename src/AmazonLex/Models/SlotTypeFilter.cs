using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record SlotTypeFilter
{
    /// <summary>
    /// The name of the field to use for filtering.
    /// </summary>
    [JsonPropertyName("name")]
    public required NameSlotTypeFilter Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value to use to filter the response.
    /// </summary>
    [JsonPropertyName("values")]
    public required IReadOnlyList<string> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operator to use for the filter. Specify EQ when the ListSlotTypes operation should return only aliases that equal the specified value. Specify CO when the ListSlotTypes operation should return aliases that contain the specified value.
    /// </summary>
    [JsonPropertyName("operator")]
    public required OperatorSlotTypeFilter Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SlotTypeFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Values.ValueEquals(other.Values)
            && Operator.ValueEquals(other.Operator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Values);
        hash.AddValue(Operator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
