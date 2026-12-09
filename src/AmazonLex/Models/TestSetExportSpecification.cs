using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record TestSetExportSpecification
{
    /// <summary>
    /// The unique identifier of the test set.
    /// </summary>
    [JsonPropertyName("testSetId")]
    public required string TestSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
