using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record BotExportSpecification
{
    /// <summary>
    /// The identifier of the bot assigned by Amazon Lex.
    /// </summary>
    [JsonPropertyName("botId")]
    public required string BotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the bot that was exported. This will be either DRAFT or the version number.
    /// </summary>
    [JsonPropertyName("botVersion")]
    public required string BotVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
