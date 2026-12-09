using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record DescribeBotReplicaResponse
{
    /// <summary>
    /// The unique bot ID of the replicated bot being monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botId")]
    public string? BotId { get; init; }

    /// <summary>
    /// The region of the replicated bot being monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicaRegion")]
    public string? ReplicaRegion { get; init; }

    /// <summary>
    /// The source region of the replicated bot being monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceRegion")]
    public string? SourceRegion { get; init; }

    /// <summary>
    /// The creation date and time of the replicated bot being monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// The operational status of the replicated bot being monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botReplicaStatus")]
    public BotReplicaStatusDescribeBotReplicaResponse? BotReplicaStatus { get; init; }

    /// <summary>
    /// The failure reasons the bot being monitored failed to replicate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeBotReplicaResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotId.ValueEquals(other.BotId)
            && ReplicaRegion.ValueEquals(other.ReplicaRegion)
            && SourceRegion.ValueEquals(other.SourceRegion)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && BotReplicaStatus.ValueEquals(other.BotReplicaStatus)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotId);
        hash.AddValue(ReplicaRegion);
        hash.AddValue(SourceRegion);
        hash.AddValue(CreationDateTime);
        hash.AddValue(BotReplicaStatus);
        hash.AddValue(FailureReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
