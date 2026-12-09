using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record Condition
{
    /// <summary>
    /// The expression string that is evaluated.
    /// </summary>
    [JsonPropertyName("expressionString")]
    public required string ExpressionString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
