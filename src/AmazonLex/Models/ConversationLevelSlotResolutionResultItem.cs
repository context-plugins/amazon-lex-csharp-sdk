using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record ConversationLevelSlotResolutionResultItem
{
    /// <summary>
    /// The intents used in the slots list for the slot resolution details.
    /// </summary>
    [JsonPropertyName("intentName")]
    public required string IntentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The slot name in the slots list for the slot resolution details.
    /// </summary>
    [JsonPropertyName("slotName")]
    public required string SlotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of matching slots used in the slots listings for the slot resolution evaluation.
    /// </summary>
    [JsonPropertyName("matchResult")]
    public required MatchResultConversationLevelSlotResolutionResultItem MatchResult
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
