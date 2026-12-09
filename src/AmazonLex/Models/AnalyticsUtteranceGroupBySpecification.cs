using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record AnalyticsUtteranceGroupBySpecification
{
    /// <summary>
    /// Specifies whether to group the utterances by their text or their state.
    /// </summary>
    [JsonPropertyName("name")]
    public required NameAnalyticsUtteranceGroupBySpecification Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
