using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record CreateIntentVersionResponse
{
    /// <summary>
    /// The name of the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An array of slot types that defines the information required to fulfill the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slots")]
    public IReadOnlyList<ModelsLexSlot>? Slots { get; init; }

    /// <summary>
    /// An array of sample utterances configured for the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sampleUtterances")]
    public IReadOnlyList<string>? SampleUtterances { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confirmationPrompt")]
    public Prompt? ConfirmationPrompt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rejectionStatement")]
    public Statement? RejectionStatement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("followUpPrompt")]
    public FollowUpPrompt? FollowUpPrompt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conclusionStatement")]
    public Statement? ConclusionStatement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dialogCodeHook")]
    public CodeHook? DialogCodeHook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fulfillmentActivity")]
    public FulfillmentActivity? FulfillmentActivity { get; init; }

    /// <summary>
    /// A unique identifier for a built-in intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentIntentSignature")]
    public string? ParentIntentSignature { get; init; }

    /// <summary>
    /// The date that the intent was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDate")]
    public DateTimeOffset? LastUpdatedDate { get; init; }

    /// <summary>
    /// The date that the intent was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; init; }

    /// <summary>
    /// The version number assigned to the new version of the intent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// Checksum of the intent version created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checksum")]
    public string? Checksum { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kendraConfiguration")]
    public ModelsLexKendraConfiguration? KendraConfiguration { get; init; }

    /// <summary>
    /// An array of InputContext objects that lists the contexts that must be active for Amazon Lex to choose the intent in a conversation with the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputContexts")]
    public IReadOnlyList<InputContext>? InputContexts { get; init; }

    /// <summary>
    /// An array of OutputContext objects that lists the contexts that the intent activates when the intent is fulfilled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputContexts")]
    public IReadOnlyList<ModelsLexOutputContext>? OutputContexts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateIntentVersionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Slots.ValueEquals(other.Slots)
            && SampleUtterances.ValueEquals(other.SampleUtterances)
            && ConfirmationPrompt.ValueEquals(other.ConfirmationPrompt)
            && RejectionStatement.ValueEquals(other.RejectionStatement)
            && FollowUpPrompt.ValueEquals(other.FollowUpPrompt)
            && ConclusionStatement.ValueEquals(other.ConclusionStatement)
            && DialogCodeHook.ValueEquals(other.DialogCodeHook)
            && FulfillmentActivity.ValueEquals(other.FulfillmentActivity)
            && ParentIntentSignature.ValueEquals(other.ParentIntentSignature)
            && LastUpdatedDate.ValueEquals(other.LastUpdatedDate)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && Version.ValueEquals(other.Version)
            && Checksum.ValueEquals(other.Checksum)
            && KendraConfiguration.ValueEquals(other.KendraConfiguration)
            && InputContexts.ValueEquals(other.InputContexts)
            && OutputContexts.ValueEquals(other.OutputContexts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Slots);
        hash.AddValue(SampleUtterances);
        hash.AddValue(ConfirmationPrompt);
        hash.AddValue(RejectionStatement);
        hash.AddValue(FollowUpPrompt);
        hash.AddValue(ConclusionStatement);
        hash.AddValue(DialogCodeHook);
        hash.AddValue(FulfillmentActivity);
        hash.AddValue(ParentIntentSignature);
        hash.AddValue(LastUpdatedDate);
        hash.AddValue(CreatedDate);
        hash.AddValue(Version);
        hash.AddValue(Checksum);
        hash.AddValue(KendraConfiguration);
        hash.AddValue(InputContexts);
        hash.AddValue(OutputContexts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
