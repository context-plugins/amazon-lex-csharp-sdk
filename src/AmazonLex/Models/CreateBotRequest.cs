using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record CreateBotRequest
{
    /// <summary>
    /// The name of the bot. The bot name must be unique in the account that creates the bot.
    /// </summary>
    [JsonPropertyName("botName")]
    public required string BotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the bot. It appears in lists to help you identify a particular bot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role that has permission to access the bot.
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
    /// A list of tags to add to the bot. You can only add tags when you create a bot. You can't use the UpdateBot operation to update tags. To update tags, use the TagResource operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botTags")]
    public IReadOnlyDictionary<string, string>? BotTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of tags to add to the test alias for a bot. You can only add tags when you create a bot. You can't use the UpdateAlias operation to update tags. To update tags on the test alias, use the TagResource operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testBotAliasTags")]
    public IReadOnlyDictionary<string, string>? TestBotAliasTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The type of a bot to create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botType")]
    public BotTypeCreateBotRequest? BotType { get; init; }

    /// <summary>
    /// The list of bot members in a network to be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botMembers")]
    public IReadOnlyList<BotMember>? BotMembers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorLogSettings")]
    public ErrorLogSettings? ErrorLogSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateBotRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotName.ValueEquals(other.BotName)
            && Description.ValueEquals(other.Description)
            && RoleArn.ValueEquals(other.RoleArn)
            && DataPrivacy.ValueEquals(other.DataPrivacy)
            && IdleSessionTtlInSeconds.ValueEquals(other.IdleSessionTtlInSeconds)
            && BotTags.ValueEquals(other.BotTags)
            && TestBotAliasTags.ValueEquals(other.TestBotAliasTags)
            && BotType.ValueEquals(other.BotType)
            && BotMembers.ValueEquals(other.BotMembers)
            && ErrorLogSettings.ValueEquals(other.ErrorLogSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotName);
        hash.AddValue(Description);
        hash.AddValue(RoleArn);
        hash.AddValue(DataPrivacy);
        hash.AddValue(IdleSessionTtlInSeconds);
        hash.AddValue(BotTags);
        hash.AddValue(TestBotAliasTags);
        hash.AddValue(BotType);
        hash.AddValue(BotMembers);
        hash.AddValue(ErrorLogSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
