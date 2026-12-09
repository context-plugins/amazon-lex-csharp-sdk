using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record PredictedIntent
{
    /// <summary>
    /// The name of the intent that Amazon Lex suggests satisfies the user's intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intentName")]
    public string? IntentName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nluIntentConfidence")]
    public IntentConfidence? NluIntentConfidence { get; init; }

    /// <summary>
    /// The slot and slot values associated with the predicted intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slots")]
    public IReadOnlyDictionary<string, string>? Slots
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PredictedIntent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntentName.ValueEquals(other.IntentName)
            && NluIntentConfidence.ValueEquals(other.NluIntentConfidence)
            && Slots.ValueEquals(other.Slots)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntentName);
        hash.AddValue(NluIntentConfidence);
        hash.AddValue(Slots);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
