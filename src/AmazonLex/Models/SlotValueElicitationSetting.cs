using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record SlotValueElicitationSetting
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultValueSpecification")]
    public SlotDefaultValueSpecification? DefaultValueSpecification { get; init; }

    /// <summary>
    /// Specifies whether the slot is required or optional.
    /// </summary>
    [JsonPropertyName("slotConstraint")]
    public required SlotConstraint SlotConstraint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promptSpecification")]
    public PromptSpecification? PromptSpecification { get; init; }

    /// <summary>
    /// If you know a specific pattern that users might respond to an Amazon Lex request for a slot value, you can provide those utterances to improve accuracy. This is optional. In most cases, Amazon Lex is capable of understanding user utterances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sampleUtterances")]
    public IReadOnlyList<SampleUtterance>? SampleUtterances { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waitAndContinueSpecification")]
    public WaitAndContinueSpecification? WaitAndContinueSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slotCaptureSetting")]
    public SlotCaptureSetting? SlotCaptureSetting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slotResolutionSetting")]
    public SlotResolutionSetting? SlotResolutionSetting { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SlotValueElicitationSetting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultValueSpecification.ValueEquals(other.DefaultValueSpecification)
            && SlotConstraint.ValueEquals(other.SlotConstraint)
            && PromptSpecification.ValueEquals(other.PromptSpecification)
            && SampleUtterances.ValueEquals(other.SampleUtterances)
            && WaitAndContinueSpecification.ValueEquals(other.WaitAndContinueSpecification)
            && SlotCaptureSetting.ValueEquals(other.SlotCaptureSetting)
            && SlotResolutionSetting.ValueEquals(other.SlotResolutionSetting)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultValueSpecification);
        hash.AddValue(SlotConstraint);
        hash.AddValue(PromptSpecification);
        hash.AddValue(SampleUtterances);
        hash.AddValue(WaitAndContinueSpecification);
        hash.AddValue(SlotCaptureSetting);
        hash.AddValue(SlotResolutionSetting);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
