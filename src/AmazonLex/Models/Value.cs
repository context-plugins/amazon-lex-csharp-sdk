using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record Value
{
    /// <summary>
    /// The part of the user's response to the slot elicitation that Amazon Lex V2 determines is relevant to the slot value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originalValue")]
    public string? OriginalValue { get; init; }

    /// <summary>
    /// The value that Amazon Lex V2 determines for the slot, given the user input. The actual value depends on the setting of the value selection strategy for the bot. You can choose to use the value entered by the user, or you can have Amazon Lex V2 choose the first value in the resolvedValues list.
    /// </summary>
    [JsonPropertyName("interpretedValue")]
    public required string InterpretedValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of values that Amazon Lex V2 determines are possible resolutions for the user input. The first value matches the interpretedValue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedValues")]
    public IReadOnlyList<string>? ResolvedValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Value? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OriginalValue.ValueEquals(other.OriginalValue)
            && InterpretedValue.ValueEquals(other.InterpretedValue)
            && ResolvedValues.ValueEquals(other.ResolvedValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OriginalValue);
        hash.AddValue(InterpretedValue);
        hash.AddValue(ResolvedValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
