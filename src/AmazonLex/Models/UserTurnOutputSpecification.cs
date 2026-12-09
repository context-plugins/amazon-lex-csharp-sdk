using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record UserTurnOutputSpecification
{
    [JsonPropertyName("intent")]
    public required UserTurnIntentOutput Intent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The contexts that are active in the turn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activeContexts")]
    public IReadOnlyList<ActiveContext>? ActiveContexts { get; init; }

    /// <summary>
    /// The transcript that is output for the user turn by the test execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transcript")]
    public string? Transcript { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserTurnOutputSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Intent.ValueEquals(other.Intent)
            && ActiveContexts.ValueEquals(other.ActiveContexts)
            && Transcript.ValueEquals(other.Transcript)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Intent);
        hash.AddValue(ActiveContexts);
        hash.AddValue(Transcript);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
