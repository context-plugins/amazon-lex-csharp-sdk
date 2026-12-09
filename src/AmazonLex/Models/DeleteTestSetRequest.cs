using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record DeleteTestSetRequest
{
    /// <summary>
    /// The test set Id of the test set to be deleted.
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
