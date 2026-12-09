using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record BotVersionReplicaSortBy
{
    /// <summary>
    /// The attribute of the sort category for the version replicated bots.
    /// </summary>
    [JsonPropertyName("attribute")]
    public string Attribute { get; } = "BotVersion";

    /// <summary>
    /// The order of the sort category for the version replicated bots.
    /// </summary>
    [JsonPropertyName("order")]
    public required OrderBotVersionReplicaSortBy Order
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
