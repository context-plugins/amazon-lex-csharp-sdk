using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record UnifiedSpeechSettings
{
    [JsonPropertyName("speechFoundationModel")]
    public required SpeechFoundationModel SpeechFoundationModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
