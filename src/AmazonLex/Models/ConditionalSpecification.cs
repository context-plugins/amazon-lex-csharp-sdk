using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record ConditionalSpecification
{
    /// <summary>
    /// Determines whether a conditional branch is active. When active is false, the conditions are not evaluated.
    /// </summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    /// <summary>
    /// A list of conditional branches. A conditional branch is made up of a condition, a response and a next step. The response and next step are executed when the condition is true.
    /// </summary>
    [JsonPropertyName("conditionalBranches")]
    public required IReadOnlyList<ConditionalBranch> ConditionalBranches
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("defaultBranch")]
    public required DefaultConditionalBranch DefaultBranch
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionalSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Active.ValueEquals(other.Active)
            && ConditionalBranches.ValueEquals(other.ConditionalBranches)
            && DefaultBranch.ValueEquals(other.DefaultBranch)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Active);
        hash.AddValue(ConditionalBranches);
        hash.AddValue(DefaultBranch);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
