using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record Specifications
{
    /// <summary>
    /// The unique identifier assigned to the slot type.
    /// </summary>
    [JsonPropertyName("slotTypeId")]
    public required string SlotTypeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("valueElicitationSetting")]
    public required SubSlotValueElicitationSetting ValueElicitationSetting
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
