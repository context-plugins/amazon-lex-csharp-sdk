using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record SlotTypeValue
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sampleValue")]
    public SampleValue? SampleValue { get; init; }

    /// <summary>
    /// Additional values related to the slot type entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("synonyms")]
    public IReadOnlyList<SampleValue>? Synonyms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SlotTypeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SampleValue.ValueEquals(other.SampleValue)
            && Synonyms.ValueEquals(other.Synonyms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SampleValue);
        hash.AddValue(Synonyms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
