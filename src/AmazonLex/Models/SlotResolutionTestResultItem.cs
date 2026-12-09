using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record SlotResolutionTestResultItem
{
    /// <summary>
    /// The name of the slot.
    /// </summary>
    [JsonPropertyName("slotName")]
    public required string SlotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("resultCounts")]
    public required SlotResolutionTestResultItemCounts ResultCounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
