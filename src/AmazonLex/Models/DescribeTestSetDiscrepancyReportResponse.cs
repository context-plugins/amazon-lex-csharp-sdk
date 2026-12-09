using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record DescribeTestSetDiscrepancyReportResponse
{
    /// <summary>
    /// The unique identifier of the test set discrepancy report to describe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetDiscrepancyReportId")]
    public string? TestSetDiscrepancyReportId { get; init; }

    /// <summary>
    /// The test set Id for the test set discrepancy report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetId")]
    public string? TestSetId { get; init; }

    /// <summary>
    /// The time and date of creation for the test set discrepancy report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public DateTimeOffset? CreationDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public TestSetDiscrepancyReportResourceTarget? Target { get; init; }

    /// <summary>
    /// The status for the test set discrepancy report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetDiscrepancyReportStatus")]
    public TestSetDiscrepancyReportStatus? TestSetDiscrepancyReportStatus { get; init; }

    /// <summary>
    /// The date and time of the last update for the test set discrepancy report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDataTime")]
    public DateTimeOffset? LastUpdatedDataTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetDiscrepancyTopErrors")]
    public TestSetDiscrepancyErrors? TestSetDiscrepancyTopErrors { get; init; }

    /// <summary>
    /// Pre-signed Amazon S3 URL to download the test set discrepancy report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testSetDiscrepancyRawOutputUrl")]
    public string? TestSetDiscrepancyRawOutputUrl { get; init; }

    /// <summary>
    /// The failure report for the test set discrepancy report generation action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<string>? FailureReasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeTestSetDiscrepancyReportResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TestSetDiscrepancyReportId.ValueEquals(other.TestSetDiscrepancyReportId)
            && TestSetId.ValueEquals(other.TestSetId)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && Target.ValueEquals(other.Target)
            && TestSetDiscrepancyReportStatus.ValueEquals(other.TestSetDiscrepancyReportStatus)
            && LastUpdatedDataTime.ValueEquals(other.LastUpdatedDataTime)
            && TestSetDiscrepancyTopErrors.ValueEquals(other.TestSetDiscrepancyTopErrors)
            && TestSetDiscrepancyRawOutputUrl.ValueEquals(other.TestSetDiscrepancyRawOutputUrl)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TestSetDiscrepancyReportId);
        hash.AddValue(TestSetId);
        hash.AddValue(CreationDateTime);
        hash.AddValue(Target);
        hash.AddValue(TestSetDiscrepancyReportStatus);
        hash.AddValue(LastUpdatedDataTime);
        hash.AddValue(TestSetDiscrepancyTopErrors);
        hash.AddValue(TestSetDiscrepancyRawOutputUrl);
        hash.AddValue(FailureReasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
