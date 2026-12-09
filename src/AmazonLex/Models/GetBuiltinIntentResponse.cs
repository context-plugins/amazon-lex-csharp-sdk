using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record GetBuiltinIntentResponse
{
    /// <summary>
    /// The unique identifier for a built-in intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signature")]
    public string? Signature { get; init; }

    /// <summary>
    /// A list of locales that the intent supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedLocales")]
    public IReadOnlyList<SupportedLocale>? SupportedLocales { get; init; }

    /// <summary>
    /// An array of BuiltinIntentSlot objects, one entry for each slot type in the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slots")]
    public IReadOnlyList<BuiltinIntentSlot>? Slots { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBuiltinIntentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Signature.ValueEquals(other.Signature)
            && SupportedLocales.ValueEquals(other.SupportedLocales)
            && Slots.ValueEquals(other.Slots)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Signature);
        hash.AddValue(SupportedLocales);
        hash.AddValue(Slots);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
