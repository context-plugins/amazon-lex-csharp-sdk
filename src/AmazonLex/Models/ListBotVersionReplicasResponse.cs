using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record ListBotVersionReplicasResponse
{
    /// <summary>
    /// The unique ID of the bots in the list of replicated bots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botId")]
    public string? BotId { get; init; }

    /// <summary>
    /// The source region used for the bots in the list of replicated bots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceRegion")]
    public string? SourceRegion { get; init; }

    /// <summary>
    /// The region used for the replicated bots in the list of replicated bots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicaRegion")]
    public string? ReplicaRegion { get; init; }

    /// <summary>
    /// The information summary used for the replicated bots in the list of replicated bots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersionReplicaSummaries")]
    public IReadOnlyList<BotVersionReplicaSummary>? BotVersionReplicaSummaries { get; init; }

    /// <summary>
    /// The next token used for the replicated bots in the list of replicated bots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListBotVersionReplicasResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotId.ValueEquals(other.BotId)
            && SourceRegion.ValueEquals(other.SourceRegion)
            && ReplicaRegion.ValueEquals(other.ReplicaRegion)
            && BotVersionReplicaSummaries.ValueEquals(other.BotVersionReplicaSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotId);
        hash.AddValue(SourceRegion);
        hash.AddValue(ReplicaRegion);
        hash.AddValue(BotVersionReplicaSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
