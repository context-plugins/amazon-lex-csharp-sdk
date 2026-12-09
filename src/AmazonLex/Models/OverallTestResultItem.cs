using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record OverallTestResultItem
{
    /// <summary>
    /// Indicates whether the conversation contains multiple turns or not.
    /// </summary>
    [JsonPropertyName("multiTurnConversation")]
    public required bool MultiTurnConversation { get; init; }

    /// <summary>
    /// The total number of overall results in the result of the test execution.
    /// </summary>
    [JsonPropertyName("totalResultCount")]
    public required int TotalResultCount { get; init; }

    /// <summary>
    /// The number of speech transcription results in the overall test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("speechTranscriptionResultCounts")]
    public IReadOnlyDictionary<string, int>? SpeechTranscriptionResultCounts
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of results that succeeded.
    /// </summary>
    [JsonPropertyName("endToEndResultCounts")]
    public required IReadOnlyDictionary<string, int> EndToEndResultCounts
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OverallTestResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MultiTurnConversation.ValueEquals(other.MultiTurnConversation)
            && TotalResultCount.ValueEquals(other.TotalResultCount)
            && SpeechTranscriptionResultCounts.ValueEquals(other.SpeechTranscriptionResultCounts)
            && EndToEndResultCounts.ValueEquals(other.EndToEndResultCounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MultiTurnConversation);
        hash.AddValue(TotalResultCount);
        hash.AddValue(SpeechTranscriptionResultCounts);
        hash.AddValue(EndToEndResultCounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
