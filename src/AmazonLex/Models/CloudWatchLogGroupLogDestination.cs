using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record CloudWatchLogGroupLogDestination
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the log group where text and metadata logs are delivered.
    /// </summary>
    [JsonPropertyName("cloudWatchLogGroupArn")]
    public required string CloudWatchLogGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The prefix of the log stream name within the log group that you specified
    /// </summary>
    [JsonPropertyName("logPrefix")]
    public required string LogPrefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
