using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record DescribeExportRequest
{
    /// <summary>
    /// The unique identifier of the export to describe.
    /// </summary>
    [JsonPropertyName("exportId")]
    public required string ExportId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
