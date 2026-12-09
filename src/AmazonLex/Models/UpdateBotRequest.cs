using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record UpdateBotRequest
{
    /// <summary>
    /// The unique identifier of the bot to update. This identifier is returned by the CreateBot operation.
    /// </summary>
    [JsonPropertyName("botId")]
    public required string BotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name of the bot. The name must be unique in the account that creates the bot.
    /// </summary>
    [JsonPropertyName("botName")]
    public required string BotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the bot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role that has permissions to access the bot.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("dataPrivacy")]
    public required DataPrivacy DataPrivacy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time, in seconds, that Amazon Lex should keep information about a user's conversation with the bot. A user interaction remains active for the amount of time specified. If no conversation occurs during this time, the session expires and Amazon Lex deletes any data provided before the timeout. You can specify between 60 (1 minute) and 86,400 (24 hours) seconds.
    /// </summary>
    [JsonPropertyName("idleSessionTTLInSeconds")]
    public required int IdleSessionTtlInSeconds { get; init; }

    /// <summary>
    /// The type of the bot to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botType")]
    public BotTypeUpdateBotRequest? BotType { get; init; }

    /// <summary>
    /// The list of bot members in the network associated with the update action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botMembers")]
    public IReadOnlyList<BotMember>? BotMembers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorLogSettings")]
    public ErrorLogSettings? ErrorLogSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateBotRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotId.ValueEquals(other.BotId)
            && BotName.ValueEquals(other.BotName)
            && Description.ValueEquals(other.Description)
            && RoleArn.ValueEquals(other.RoleArn)
            && DataPrivacy.ValueEquals(other.DataPrivacy)
            && IdleSessionTtlInSeconds.ValueEquals(other.IdleSessionTtlInSeconds)
            && BotType.ValueEquals(other.BotType)
            && BotMembers.ValueEquals(other.BotMembers)
            && ErrorLogSettings.ValueEquals(other.ErrorLogSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotId);
        hash.AddValue(BotName);
        hash.AddValue(Description);
        hash.AddValue(RoleArn);
        hash.AddValue(DataPrivacy);
        hash.AddValue(IdleSessionTtlInSeconds);
        hash.AddValue(BotType);
        hash.AddValue(BotMembers);
        hash.AddValue(ErrorLogSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
