using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record BotAliasReplicaSummary
{
    /// <summary>
    /// The bot alias ID for all the alias bot replications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasId")]
    public string? BotAliasId { get; init; }

    /// <summary>
    /// The replication statuses for all the alias bot replications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botAliasReplicationStatus")]
    public BotAliasReplicationStatus? BotAliasReplicationStatus { get; init; }

    /// <summary>
    /// The bot version for all the alias bot replications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersion")]
    public string? BotVersion { get; init; }

    /// <summary>
    /// The creation time and date for all the alias bot replications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// The last time and date updated for all the alias bot replications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    /// <summary>
    /// The reasons for failure for the aliases bot replications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BotAliasReplicaSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotAliasId.ValueEquals(other.BotAliasId)
            && BotAliasReplicationStatus.ValueEquals(other.BotAliasReplicationStatus)
            && BotVersion.ValueEquals(other.BotVersion)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotAliasId);
        hash.AddValue(BotAliasReplicationStatus);
        hash.AddValue(BotVersion);
        hash.AddValue(CreationDateTime);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(FailureReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
