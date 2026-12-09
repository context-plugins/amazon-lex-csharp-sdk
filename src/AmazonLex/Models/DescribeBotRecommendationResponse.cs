using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record DescribeBotRecommendationResponse
{
    /// <summary>
    /// The identifier of the bot associated with the bot recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botId")]
    public string? BotId { get; init; }

    /// <summary>
    /// The version of the bot associated with the bot recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersion")]
    public string? BotVersion { get; init; }

    /// <summary>
    /// The identifier of the language and locale of the bot recommendation to describe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localeId")]
    public string? LocaleId { get; init; }

    /// <summary>
    /// The status of the bot recommendation. If the status is Failed, then the reasons for the failure are listed in the failureReasons field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botRecommendationStatus")]
    public BotRecommendationStatus? BotRecommendationStatus { get; init; }

    /// <summary>
    /// The identifier of the bot recommendation being described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botRecommendationId")]
    public string? BotRecommendationId { get; init; }

    /// <summary>
    /// If botRecommendationStatus is Failed, Amazon Lex explains why.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// The date and time that the bot recommendation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// The date and time that the bot recommendation was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transcriptSourceSetting")]
    public TranscriptSourceSetting? TranscriptSourceSetting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionSetting")]
    public EncryptionSetting? EncryptionSetting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botRecommendationResults")]
    public BotRecommendationResults? BotRecommendationResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeBotRecommendationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotId.ValueEquals(other.BotId)
            && BotVersion.ValueEquals(other.BotVersion)
            && LocaleId.ValueEquals(other.LocaleId)
            && BotRecommendationStatus.ValueEquals(other.BotRecommendationStatus)
            && BotRecommendationId.ValueEquals(other.BotRecommendationId)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
            && TranscriptSourceSetting.ValueEquals(other.TranscriptSourceSetting)
            && EncryptionSetting.ValueEquals(other.EncryptionSetting)
            && BotRecommendationResults.ValueEquals(other.BotRecommendationResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotId);
        hash.AddValue(BotVersion);
        hash.AddValue(LocaleId);
        hash.AddValue(BotRecommendationStatus);
        hash.AddValue(BotRecommendationId);
        hash.AddValue(FailureReasons);
        hash.AddValue(CreationDateTime);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(TranscriptSourceSetting);
        hash.AddValue(EncryptionSetting);
        hash.AddValue(BotRecommendationResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
