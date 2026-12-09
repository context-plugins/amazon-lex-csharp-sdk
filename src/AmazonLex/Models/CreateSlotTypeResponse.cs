using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record CreateSlotTypeResponse
{
    /// <summary>
    /// The unique identifier assigned to the slot type. Use this to identify the slot type in the UpdateSlotType and DeleteSlotType operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slotTypeId")]
    public string? SlotTypeId { get; init; }

    /// <summary>
    /// The name specified for the slot type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slotTypeName")]
    public string? SlotTypeName { get; init; }

    /// <summary>
    /// The description specified for the slot type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The list of values that the slot type can assume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slotTypeValues")]
    public IReadOnlyList<SlotTypeValue>? SlotTypeValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valueSelectionSetting")]
    public SlotValueSelectionSetting? ValueSelectionSetting { get; init; }

    /// <summary>
    /// The signature of the base slot type specified for the slot type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentSlotTypeSignature")]
    public string? ParentSlotTypeSignature { get; init; }

    /// <summary>
    /// The identifier for the bot associated with the slot type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botId")]
    public string? BotId { get; init; }

    /// <summary>
    /// The version of the bot associated with the slot type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("botVersion")]
    public string? BotVersion { get; init; }

    /// <summary>
    /// The specified language and local specified for the slot type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localeId")]
    public string? LocaleId { get; init; }

    /// <summary>
    /// A timestamp of the date and time that the slot type was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalSourceSetting")]
    public ExternalSourceSetting? ExternalSourceSetting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compositeSlotTypeSetting")]
    public CompositeSlotTypeSetting? CompositeSlotTypeSetting { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateSlotTypeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SlotTypeId.ValueEquals(other.SlotTypeId)
            && SlotTypeName.ValueEquals(other.SlotTypeName)
            && Description.ValueEquals(other.Description)
            && SlotTypeValues.ValueEquals(other.SlotTypeValues)
            && ValueSelectionSetting.ValueEquals(other.ValueSelectionSetting)
            && ParentSlotTypeSignature.ValueEquals(other.ParentSlotTypeSignature)
            && BotId.ValueEquals(other.BotId)
            && BotVersion.ValueEquals(other.BotVersion)
            && LocaleId.ValueEquals(other.LocaleId)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && ExternalSourceSetting.ValueEquals(other.ExternalSourceSetting)
            && CompositeSlotTypeSetting.ValueEquals(other.CompositeSlotTypeSetting)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SlotTypeId);
        hash.AddValue(SlotTypeName);
        hash.AddValue(Description);
        hash.AddValue(SlotTypeValues);
        hash.AddValue(ValueSelectionSetting);
        hash.AddValue(ParentSlotTypeSignature);
        hash.AddValue(BotId);
        hash.AddValue(BotVersion);
        hash.AddValue(LocaleId);
        hash.AddValue(CreationDateTime);
        hash.AddValue(ExternalSourceSetting);
        hash.AddValue(CompositeSlotTypeSetting);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
