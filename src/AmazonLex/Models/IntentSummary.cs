using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record IntentSummary
{
    /// <summary>
    /// The unique identifier assigned to the intent. Use this ID to get detailed information about the intent with the DescribeIntent operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intentId")]
    public string? IntentId { get; init; }

    /// <summary>
    /// The name of the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intentName")]
    public string? IntentName { get; init; }

    /// <summary>
    /// The display name of the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intentDisplayName")]
    public string? IntentDisplayName { get; init; }

    /// <summary>
    /// The description of the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// If this intent is derived from a built-in intent, the name of the parent intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentIntentSignature")]
    public string? ParentIntentSignature { get; init; }

    /// <summary>
    /// The input contexts that must be active for this intent to be considered for recognition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputContexts")]
    public IReadOnlyList<InputContext>? InputContexts { get; init; }

    /// <summary>
    /// The output contexts that are activated when this intent is fulfilled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputContexts")]
    public IReadOnlyList<OutputContext>? OutputContexts { get; init; }

    /// <summary>
    /// The timestamp of the date and time that the intent was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IntentSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntentId.ValueEquals(other.IntentId)
            && IntentName.ValueEquals(other.IntentName)
            && IntentDisplayName.ValueEquals(other.IntentDisplayName)
            && Description.ValueEquals(other.Description)
            && ParentIntentSignature.ValueEquals(other.ParentIntentSignature)
            && InputContexts.ValueEquals(other.InputContexts)
            && OutputContexts.ValueEquals(other.OutputContexts)
            && LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntentId);
        hash.AddValue(IntentName);
        hash.AddValue(IntentDisplayName);
        hash.AddValue(Description);
        hash.AddValue(ParentIntentSignature);
        hash.AddValue(InputContexts);
        hash.AddValue(OutputContexts);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
