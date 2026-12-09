using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record GetUtterancesViewRequest
{
    /// <summary>
    /// The name of the bot for which utterance information should be returned.
    /// </summary>
    [JsonPropertyName("botName")]
    public required string BotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of bot versions for which utterance information should be returned. The limit is 5 versions per request.
    /// </summary>
    [JsonPropertyName("botVersions")]
    public required IReadOnlyList<string> BotVersions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// To return utterances that were recognized and handled, use Detected. To return utterances that were not recognized, use Missed.
    /// </summary>
    [JsonPropertyName("statusType")]
    public required StatusType StatusType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetUtterancesViewRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotName.ValueEquals(other.BotName)
            && BotVersions.ValueEquals(other.BotVersions)
            && StatusType.ValueEquals(other.StatusType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotName);
        hash.AddValue(BotVersions);
        hash.AddValue(StatusType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
