using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record TestSetDiscrepancyErrors
{
    /// <summary>
    /// Contains information about discrepancies found for intents between the test set and the bot.
    /// </summary>
    [JsonPropertyName("intentDiscrepancies")]
    public required IReadOnlyList<TestSetIntentDiscrepancyItem> IntentDiscrepancies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contains information about discrepancies found for slots between the test set and the bot.
    /// </summary>
    [JsonPropertyName("slotDiscrepancies")]
    public required IReadOnlyList<TestSetSlotDiscrepancyItem> SlotDiscrepancies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestSetDiscrepancyErrors? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntentDiscrepancies.ValueEquals(other.IntentDiscrepancies)
            && SlotDiscrepancies.ValueEquals(other.SlotDiscrepancies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntentDiscrepancies);
        hash.AddValue(SlotDiscrepancies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
