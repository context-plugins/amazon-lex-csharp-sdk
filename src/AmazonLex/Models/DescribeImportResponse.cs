using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record DescribeImportResponse
{
    /// <summary>
    /// The unique identifier of the described import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importId")]
    public string? ImportId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceSpecification")]
    public ImportResourceSpecification? ResourceSpecification { get; init; }

    /// <summary>
    /// The unique identifier that Amazon Lex assigned to the resource created by the import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importedResourceId")]
    public string? ImportedResourceId { get; init; }

    /// <summary>
    /// The name of the imported resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importedResourceName")]
    public string? ImportedResourceName { get; init; }

    /// <summary>
    /// The strategy used when there was a name conflict between the imported resource and an existing resource. When the merge strategy is FailOnConflict existing resources are not overwritten and the import fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mergeStrategy")]
    public MergeStrategy? MergeStrategy { get; init; }

    /// <summary>
    /// The status of the import process. When the status is Completed the resource is imported and ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importStatus")]
    public ImportStatusDescribeImportResponse? ImportStatus { get; init; }

    /// <summary>
    /// If the importStatus field is Failed, this provides one or more reasons for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// The date and time that the import was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// The date and time that the import was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeImportResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImportId.ValueEquals(other.ImportId)
            && ResourceSpecification.ValueEquals(other.ResourceSpecification)
            && ImportedResourceId.ValueEquals(other.ImportedResourceId)
            && ImportedResourceName.ValueEquals(other.ImportedResourceName)
            && MergeStrategy.ValueEquals(other.MergeStrategy)
            && ImportStatus.ValueEquals(other.ImportStatus)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImportId);
        hash.AddValue(ResourceSpecification);
        hash.AddValue(ImportedResourceId);
        hash.AddValue(ImportedResourceName);
        hash.AddValue(MergeStrategy);
        hash.AddValue(ImportStatus);
        hash.AddValue(FailureReasons);
        hash.AddValue(CreationDateTime);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
