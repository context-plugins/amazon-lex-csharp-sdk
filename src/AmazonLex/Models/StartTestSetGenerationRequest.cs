using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record StartTestSetGenerationRequest
{
    /// <summary>
    /// The test set name for the test set generation request.
    /// </summary>
    [JsonPropertyName("testSetName")]
    public required string TestSetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The test set description for the test set generation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("storageLocation")]
    public required TestSetStorageLocation StorageLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("generationDataSource")]
    public required TestSetGenerationDataSource GenerationDataSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The roleARN used for any operation in the test set to access resources in the Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of tags to add to the test set. You can only add tags when you import/generate a new test set. You can't use the UpdateTestSet operation to update tags. To update tags, use the TagResource operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetTags")]
    public IReadOnlyDictionary<string, string>? TestSetTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartTestSetGenerationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TestSetName.ValueEquals(other.TestSetName)
            && Description.ValueEquals(other.Description)
            && StorageLocation.ValueEquals(other.StorageLocation)
            && GenerationDataSource.ValueEquals(other.GenerationDataSource)
            && RoleArn.ValueEquals(other.RoleArn)
            && TestSetTags.ValueEquals(other.TestSetTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TestSetName);
        hash.AddValue(Description);
        hash.AddValue(StorageLocation);
        hash.AddValue(GenerationDataSource);
        hash.AddValue(RoleArn);
        hash.AddValue(TestSetTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
