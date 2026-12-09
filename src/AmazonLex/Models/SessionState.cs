using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record SessionState
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dialogAction")]
    public RuntimeV2LexDialogAction? DialogAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intent")]
    public Intent? Intent { get; init; }

    /// <summary>
    /// One or more contexts that indicate to Amazon Lex V2 the context of a request. When a context is active, Amazon Lex V2 considers intents with the matching context as a trigger as the next intent in a session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activeContexts")]
    public IReadOnlyList<RuntimeV2LexActiveContext>? ActiveContexts { get; init; }

    /// <summary>
    /// Map of key/value pairs representing session-specific context information. It contains application information passed between Amazon Lex V2 and a client application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionAttributes")]
    public IReadOnlyDictionary<string, string>? SessionAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique identifier for a specific request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originatingRequestId")]
    public string? OriginatingRequestId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeHints")]
    public RuntimeHints? RuntimeHints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DialogAction.ValueEquals(other.DialogAction)
            && Intent.ValueEquals(other.Intent)
            && ActiveContexts.ValueEquals(other.ActiveContexts)
            && SessionAttributes.ValueEquals(other.SessionAttributes)
            && OriginatingRequestId.ValueEquals(other.OriginatingRequestId)
            && RuntimeHints.ValueEquals(other.RuntimeHints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DialogAction);
        hash.AddValue(Intent);
        hash.AddValue(ActiveContexts);
        hash.AddValue(SessionAttributes);
        hash.AddValue(OriginatingRequestId);
        hash.AddValue(RuntimeHints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
