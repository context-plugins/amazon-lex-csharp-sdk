using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record SubSlotValueElicitationSetting
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultValueSpecification")]
    public SlotDefaultValueSpecification? DefaultValueSpecification { get; init; }

    [JsonPropertyName("promptSpecification")]
    public required PromptSpecification PromptSpecification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If you know a specific pattern that users might respond to an Amazon Lex request for a sub slot value, you can provide those utterances to improve accuracy. This is optional. In most cases Amazon Lex is capable of understanding user utterances. This is similar to SampleUtterances for slots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sampleUtterances")]
    public IReadOnlyList<SampleUtterance>? SampleUtterances { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waitAndContinueSpecification")]
    public WaitAndContinueSpecification? WaitAndContinueSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubSlotValueElicitationSetting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultValueSpecification.ValueEquals(other.DefaultValueSpecification)
            && PromptSpecification.ValueEquals(other.PromptSpecification)
            && SampleUtterances.ValueEquals(other.SampleUtterances)
            && WaitAndContinueSpecification.ValueEquals(other.WaitAndContinueSpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultValueSpecification);
        hash.AddValue(PromptSpecification);
        hash.AddValue(SampleUtterances);
        hash.AddValue(WaitAndContinueSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
