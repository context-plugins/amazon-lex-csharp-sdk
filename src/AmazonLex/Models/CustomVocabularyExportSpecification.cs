using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record CustomVocabularyExportSpecification
{
    /// <summary>
    /// The identifier of the bot that contains the custom vocabulary to export.
    /// </summary>
    [JsonPropertyName("botId")]
    public required string BotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the bot that contains the custom vocabulary to export.
    /// </summary>
    [JsonPropertyName("botVersion")]
    public required string BotVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locale of the bot that contains the custom vocabulary to export.
    /// </summary>
    [JsonPropertyName("localeId")]
    public required string LocaleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
