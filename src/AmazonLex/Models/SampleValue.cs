using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record SampleValue
{
    /// <summary>
    /// The value that can be used for a slot type.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
