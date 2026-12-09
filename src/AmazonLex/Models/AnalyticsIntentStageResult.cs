using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record AnalyticsIntentStageResult
{
    /// <summary>
    /// A list of objects containing the criteria you requested for binning results and the values of the bins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("binKeys")]
    public IReadOnlyList<AnalyticsBinKey>? BinKeys { get; init; }

    /// <summary>
    /// A list of objects containing the criteria you requested for grouping results and the values of the bins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupByKeys")]
    public IReadOnlyList<AnalyticsIntentStageGroupByKey>? GroupByKeys { get; init; }

    /// <summary>
    /// A list of objects, each of which contains a metric you want to list, the statistic for the metric you want to return, and the method by which to organize the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricsResults")]
    public IReadOnlyList<AnalyticsIntentStageMetricResult>? MetricsResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalyticsIntentStageResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BinKeys.ValueEquals(other.BinKeys)
            && GroupByKeys.ValueEquals(other.GroupByKeys)
            && MetricsResults.ValueEquals(other.MetricsResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BinKeys);
        hash.AddValue(GroupByKeys);
        hash.AddValue(MetricsResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
