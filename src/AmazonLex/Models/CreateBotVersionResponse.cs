using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record CreateBotVersionResponse
{
    /// <summary>
    /// The bot identifier specified in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botId")]
    public string? BotId { get; init; }

    /// <summary>
    /// The description of the version specified in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The version number assigned to the version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersion")]
    public string? BotVersion { get; init; }

    /// <summary>
    /// The source versions used for each locale in the new version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersionLocaleSpecification")]
    public IReadOnlyDictionary<string, BotVersionLocaleDetails>? BotVersionLocaleSpecification
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// When you send a request to create or update a bot, Amazon Lex sets the status response element to Creating. After Amazon Lex builds the bot, it sets status to Available. If Amazon Lex can't build the bot, it sets status to Failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botStatus")]
    public BotStatusCreateBotVersionResponse? BotStatus { get; init; }

    /// <summary>
    /// A timestamp of the date and time that the version was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateBotVersionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotId.ValueEquals(other.BotId)
            && Description.ValueEquals(other.Description)
            && BotVersion.ValueEquals(other.BotVersion)
            && BotVersionLocaleSpecification.ValueEquals(other.BotVersionLocaleSpecification)
            && BotStatus.ValueEquals(other.BotStatus)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotId);
        hash.AddValue(Description);
        hash.AddValue(BotVersion);
        hash.AddValue(BotVersionLocaleSpecification);
        hash.AddValue(BotStatus);
        hash.AddValue(CreationDateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
