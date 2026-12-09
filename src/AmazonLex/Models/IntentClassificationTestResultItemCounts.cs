using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record IntentClassificationTestResultItemCounts
{
    /// <summary>
    /// The total number of results in the intent classification test.
    /// </summary>
    [JsonPropertyName("totalResultCount")]
    public required int TotalResultCount { get; init; }

    /// <summary>
    /// The number of matched, mismatched, and execution error results for speech transcription for the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("speechTranscriptionResultCounts")]
    public IReadOnlyDictionary<string, int>? SpeechTranscriptionResultCounts
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of matched and mismatched results for intent recognition for the intent.
    /// </summary>
    [JsonPropertyName("intentMatchResultCounts")]
    public required IReadOnlyDictionary<string, int> IntentMatchResultCounts
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IntentClassificationTestResultItemCounts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalResultCount.ValueEquals(other.TotalResultCount)
            && SpeechTranscriptionResultCounts.ValueEquals(other.SpeechTranscriptionResultCounts)
            && IntentMatchResultCounts.ValueEquals(other.IntentMatchResultCounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalResultCount);
        hash.AddValue(SpeechTranscriptionResultCounts);
        hash.AddValue(IntentMatchResultCounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
