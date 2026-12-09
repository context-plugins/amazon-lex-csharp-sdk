using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record IntentLevelSlotResolutionTestResultItem
{
    /// <summary>
    /// The name of the intent that was recognized.
    /// </summary>
    [JsonPropertyName("intentName")]
    public required string IntentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the conversation involves multiple turns or not.
    /// </summary>
    [JsonPropertyName("multiTurnConversation")]
    public required bool MultiTurnConversation { get; init; }

    /// <summary>
    /// The results for the slot resolution in the test execution result.
    /// </summary>
    [JsonPropertyName("slotResolutionResults")]
    public required IReadOnlyList<SlotResolutionTestResultItem> SlotResolutionResults
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IntentLevelSlotResolutionTestResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntentName.ValueEquals(other.IntentName)
            && MultiTurnConversation.ValueEquals(other.MultiTurnConversation)
            && SlotResolutionResults.ValueEquals(other.SlotResolutionResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntentName);
        hash.AddValue(MultiTurnConversation);
        hash.AddValue(SlotResolutionResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
