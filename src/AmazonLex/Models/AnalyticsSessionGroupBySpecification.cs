using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record AnalyticsSessionGroupBySpecification
{
    /// <summary>
    /// Specifies whether to group the session by their end state or their locale.
    /// </summary>
    [JsonPropertyName("name")]
    public required NameAnalyticsSessionGroupBySpecification Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
