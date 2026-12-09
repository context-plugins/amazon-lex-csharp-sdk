using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record DescribeTestSetGenerationResponse
{
    /// <summary>
    /// The unique identifier of the test set generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetGenerationId")]
    public string? TestSetGenerationId { get; init; }

    /// <summary>
    /// The status for the test set generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetGenerationStatus")]
    public TestSetGenerationStatus? TestSetGenerationStatus { get; init; }

    /// <summary>
    /// The reasons the test set generation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    /// <summary>
    /// The unique identifier for the test set created for the generated test set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetId")]
    public string? TestSetId { get; init; }

    /// <summary>
    /// The test set name for the generated test set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetName")]
    public string? TestSetName { get; init; }

    /// <summary>
    /// The test set description for the test set generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageLocation")]
    public TestSetStorageLocation? StorageLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generationDataSource")]
    public TestSetGenerationDataSource? GenerationDataSource { get; init; }

    /// <summary>
    /// The roleARN of the test set used for the test set generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The creation date and time for the test set generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    /// <summary>
    /// The date and time of the last update for the test set generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeTestSetGenerationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TestSetGenerationId.ValueEquals(other.TestSetGenerationId)
            && TestSetGenerationStatus.ValueEquals(other.TestSetGenerationStatus)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && TestSetId.ValueEquals(other.TestSetId)
            && TestSetName.ValueEquals(other.TestSetName)
            && Description.ValueEquals(other.Description)
            && StorageLocation.ValueEquals(other.StorageLocation)
            && GenerationDataSource.ValueEquals(other.GenerationDataSource)
            && RoleArn.ValueEquals(other.RoleArn)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TestSetGenerationId);
        hash.AddValue(TestSetGenerationStatus);
        hash.AddValue(FailureReasons);
        hash.AddValue(TestSetId);
        hash.AddValue(TestSetName);
        hash.AddValue(Description);
        hash.AddValue(StorageLocation);
        hash.AddValue(GenerationDataSource);
        hash.AddValue(RoleArn);
        hash.AddValue(CreationDateTime);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
