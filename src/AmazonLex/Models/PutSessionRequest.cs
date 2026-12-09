using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record PutSessionRequest
{
    /// <summary>
    /// The identifier of the bot that receives the session data.
    /// </summary>
    [JsonPropertyName("botId")]
    public required string BotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The alias identifier of the bot that receives the session data.
    /// </summary>
    [JsonPropertyName("botAliasId")]
    public required string BotAliasId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locale where the session is in use.
    /// </summary>
    [JsonPropertyName("localeId")]
    public required string LocaleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the session that receives the session data.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of messages to send to the user. Messages are sent in the order that they are defined in the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messages")]
    public IReadOnlyList<RuntimeV2LexMessage>? Messages { get; init; }

    [JsonPropertyName("sessionState")]
    public required SessionState SessionState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request-specific information passed between Amazon Lex V2 and the client application. The namespace x-amz-lex: is reserved for special attributes. Don't create any request attributes with the prefix x-amz-lex:.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestAttributes")]
    public IReadOnlyDictionary<string, string>? RequestAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The message that Amazon Lex V2 returns in the response can be either text or speech depending on the value of this parameter. If the value is text/plain; charset=utf-8, Amazon Lex V2 returns text in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseContentType")]
    public string? ResponseContentType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutSessionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotId.ValueEquals(other.BotId)
            && BotAliasId.ValueEquals(other.BotAliasId)
            && LocaleId.ValueEquals(other.LocaleId)
            && SessionId.ValueEquals(other.SessionId)
            && Messages.ValueEquals(other.Messages)
            && SessionState.ValueEquals(other.SessionState)
            && RequestAttributes.ValueEquals(other.RequestAttributes)
            && ResponseContentType.ValueEquals(other.ResponseContentType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotId);
        hash.AddValue(BotAliasId);
        hash.AddValue(LocaleId);
        hash.AddValue(SessionId);
        hash.AddValue(Messages);
        hash.AddValue(SessionState);
        hash.AddValue(RequestAttributes);
        hash.AddValue(ResponseContentType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
