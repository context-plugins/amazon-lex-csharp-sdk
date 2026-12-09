using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record SlotDefaultValueSpecification
{
    /// <summary>
    /// A list of default values. Amazon Lex chooses the default value to use in the order that they are presented in the list.
    /// </summary>
    [JsonPropertyName("defaultValueList")]
    public required IReadOnlyList<SlotDefaultValue> DefaultValueList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SlotDefaultValueSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultValueList.ValueEquals(other.DefaultValueList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultValueList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
