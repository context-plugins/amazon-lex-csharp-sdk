using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record UpdateBotAliasRequest
{
    /// <summary>
    /// The unique identifier of the bot alias.
    /// </summary>
    [JsonPropertyName("botAliasId")]
    public required string BotAliasId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name to assign to the bot alias.
    /// </summary>
    [JsonPropertyName("botAliasName")]
    public required string BotAliasName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new description to assign to the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The new bot version to assign to the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersion")]
    public string? BotVersion { get; init; }

    /// <summary>
    /// The new Lambda functions to use in each locale for the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasLocaleSettings")]
    public IReadOnlyDictionary<string, BotAliasLocaleSettings>? BotAliasLocaleSettings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conversationLogSettings")]
    public ConversationLogSettings? ConversationLogSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentimentAnalysisSettings")]
    public SentimentAnalysisSettings? SentimentAnalysisSettings { get; init; }

    /// <summary>
    /// The identifier of the bot with the updated alias.
    /// </summary>
    [JsonPropertyName("botId")]
    public required string BotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateBotAliasRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotAliasId.ValueEquals(other.BotAliasId)
            && BotAliasName.ValueEquals(other.BotAliasName)
            && Description.ValueEquals(other.Description)
            && BotVersion.ValueEquals(other.BotVersion)
            && BotAliasLocaleSettings.ValueEquals(other.BotAliasLocaleSettings)
            && ConversationLogSettings.ValueEquals(other.ConversationLogSettings)
            && SentimentAnalysisSettings.ValueEquals(other.SentimentAnalysisSettings)
            && BotId.ValueEquals(other.BotId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotAliasId);
        hash.AddValue(BotAliasName);
        hash.AddValue(Description);
        hash.AddValue(BotVersion);
        hash.AddValue(BotAliasLocaleSettings);
        hash.AddValue(ConversationLogSettings);
        hash.AddValue(SentimentAnalysisSettings);
        hash.AddValue(BotId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
