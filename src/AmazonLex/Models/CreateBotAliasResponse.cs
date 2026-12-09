using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record CreateBotAliasResponse
{
    /// <summary>
    /// The unique identifier of the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasId")]
    public string? BotAliasId { get; init; }

    /// <summary>
    /// The name specified for the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasName")]
    public string? BotAliasName { get; init; }

    /// <summary>
    /// The description specified for the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The version of the bot associated with this alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersion")]
    public string? BotVersion { get; init; }

    /// <summary>
    /// Configuration information for a specific locale.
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
    /// The current status of the alias. The alias is first put into the Creating state. When the alias is ready to be used, it is put into the Available state. You can use the DescribeBotAlias operation to get the current state of an alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasStatus")]
    public BotAliasStatusCreateBotAliasResponse? BotAliasStatus { get; init; }

    /// <summary>
    /// The unique identifier of the bot that this alias applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botId")]
    public string? BotId { get; init; }

    /// <summary>
    /// A Unix timestamp indicating the date and time that the bot alias was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// A list of tags associated with the bot alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateBotAliasResponse? other)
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
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
