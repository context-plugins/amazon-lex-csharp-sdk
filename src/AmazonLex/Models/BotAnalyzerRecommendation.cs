using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record BotAnalyzerRecommendation
{
    [JsonPropertyName("issueLocation")]
    public required IssueLocation IssueLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The priority level of the recommendation. Valid Values: High | Medium | Low
    /// </summary>
    [JsonPropertyName("priority")]
    public required Priority Priority
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A detailed description of the identified configuration issue.
    /// </summary>
    [JsonPropertyName("issueDescription")]
    public required string IssueDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The recommended solution to address the identified issue.
    /// </summary>
    [JsonPropertyName("proposedFix")]
    public required string ProposedFix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
