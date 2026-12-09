using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record PromptSpecification
{
    /// <summary>
    /// A collection of messages that Amazon Lex can send to the user. Amazon Lex chooses the actual message to send at runtime.
    /// </summary>
    [JsonPropertyName("messageGroups")]
    public required IReadOnlyList<MessageGroup> MessageGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of times the bot tries to elicit a response from the user using this prompt.
    /// </summary>
    [JsonPropertyName("maxRetries")]
    public required int MaxRetries { get; init; }

    /// <summary>
    /// Indicates whether the user can interrupt a speech prompt from the bot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowInterrupt")]
    public bool? AllowInterrupt { get; init; }

    /// <summary>
    /// Indicates how a message is selected from a message group among retries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messageSelectionStrategy")]
    public MessageSelectionStrategy? MessageSelectionStrategy { get; init; }

    /// <summary>
    /// Specifies the advanced settings on each attempt of the prompt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptAttemptsSpecification")]
    public IReadOnlyDictionary<string, PromptAttemptSpecification>? PromptAttemptsSpecification
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PromptSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MessageGroups.ValueEquals(other.MessageGroups)
            && MaxRetries.ValueEquals(other.MaxRetries)
            && AllowInterrupt.ValueEquals(other.AllowInterrupt)
            && MessageSelectionStrategy.ValueEquals(other.MessageSelectionStrategy)
            && PromptAttemptsSpecification.ValueEquals(other.PromptAttemptsSpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MessageGroups);
        hash.AddValue(MaxRetries);
        hash.AddValue(AllowInterrupt);
        hash.AddValue(MessageSelectionStrategy);
        hash.AddValue(PromptAttemptsSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
