using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record UpdateBotAliasResponse
{
    /// <summary>
    /// The identifier of the updated bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasId")]
    public string? BotAliasId { get; init; }

    /// <summary>
    /// The updated name of the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasName")]
    public string? BotAliasName { get; init; }

    /// <summary>
    /// The updated description of the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The updated version of the bot that the alias points to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersion")]
    public string? BotVersion { get; init; }

    /// <summary>
    /// The updated Lambda functions to use in each locale for the bot alias.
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
    /// The current status of the bot alias. When the status is Available the alias is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasStatus")]
    public BotAliasStatusUpdateBotAliasResponse? BotAliasStatus { get; init; }

    /// <summary>
    /// The identifier of the bot with the updated alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botId")]
    public string? BotId { get; init; }

    /// <summary>
    /// A timestamp of the date and time that the bot was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// A timestamp of the date and time that the bot was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateBotAliasResponse? other)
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
            && BotAliasStatus.ValueEquals(other.BotAliasStatus)
            && BotId.ValueEquals(other.BotId)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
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
        hash.AddValue(BotAliasStatus);
        hash.AddValue(BotId);
        hash.AddValue(CreationDateTime);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
