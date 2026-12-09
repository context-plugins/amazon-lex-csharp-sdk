using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record TestSetImportResourceSpecification
{
    /// <summary>
    /// The name of the test set.
    /// </summary>
    [JsonPropertyName("testSetName")]
    public required string TestSetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the test set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role that has permission to access the test set.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("storageLocation")]
    public required TestSetStorageLocation StorageLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("importInputLocation")]
    public required TestSetImportInputLocation ImportInputLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the test-set being imported contains written or spoken data.
    /// </summary>
    [JsonPropertyName("modality")]
    public required Modality Modality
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

    public virtual bool Equals(TestSetImportResourceSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TestSetName.ValueEquals(other.TestSetName)
            && Description.ValueEquals(other.Description)
            && RoleArn.ValueEquals(other.RoleArn)
            && StorageLocation.ValueEquals(other.StorageLocation)
            && ImportInputLocation.ValueEquals(other.ImportInputLocation)
            && Modality.ValueEquals(other.Modality)
            && TestSetTags.ValueEquals(other.TestSetTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TestSetName);
        hash.AddValue(Description);
        hash.AddValue(RoleArn);
        hash.AddValue(StorageLocation);
        hash.AddValue(ImportInputLocation);
        hash.AddValue(Modality);
        hash.AddValue(TestSetTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
