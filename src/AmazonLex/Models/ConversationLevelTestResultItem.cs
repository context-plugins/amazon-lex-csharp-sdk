using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record ConversationLevelTestResultItem
{
    /// <summary>
    /// The conversation Id of the test result evaluation item.
    /// </summary>
    [JsonPropertyName("conversationId")]
    public required string ConversationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end-to-end success or failure of the test result evaluation item.
    /// </summary>
    [JsonPropertyName("endToEndResult")]
    public required EndToEndResultConversationLevelTestResultItem EndToEndResult
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The speech transcription success or failure of the test result evaluation item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("speechTranscriptionResult")]
    public SpeechTranscriptionResultConversationLevelTestResultItem? SpeechTranscriptionResult { get; init; }

    /// <summary>
    /// The intent classification of the test result evaluation item.
    /// </summary>
    [JsonPropertyName("intentClassificationResults")]
    public required IReadOnlyList<ConversationLevelIntentClassificationResultItem> IntentClassificationResults
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The slot success or failure of the test result evaluation item.
    /// </summary>
    [JsonPropertyName("slotResolutionResults")]
    public required IReadOnlyList<ConversationLevelSlotResolutionResultItem> SlotResolutionResults
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConversationLevelTestResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConversationId.ValueEquals(other.ConversationId)
            && EndToEndResult.ValueEquals(other.EndToEndResult)
            && SpeechTranscriptionResult.ValueEquals(other.SpeechTranscriptionResult)
            && IntentClassificationResults.ValueEquals(other.IntentClassificationResults)
            && SlotResolutionResults.ValueEquals(other.SlotResolutionResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConversationId);
        hash.AddValue(EndToEndResult);
        hash.AddValue(SpeechTranscriptionResult);
        hash.AddValue(IntentClassificationResults);
        hash.AddValue(SlotResolutionResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
