using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;
using AmazonLex.Models.Enums;

namespace AmazonLex.Models;

public record SearchAssociatedTranscriptsRequest
{
    /// <summary>
    /// The unique identifier of the bot associated with the transcripts that you are searching.
    /// </summary>
    [JsonPropertyName("botId")]
    public required string BotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the bot containing the transcripts that you are searching.
    /// </summary>
    [JsonPropertyName("botVersion")]
    public required string BotVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the language and locale of the transcripts to search. The string must match one of the supported locales. For more information, see Supported languages
    /// </summary>
    [JsonPropertyName("localeId")]
    public required string LocaleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the bot recommendation associated with the transcripts to search.
    /// </summary>
    [JsonPropertyName("botRecommendationId")]
    public required string BotRecommendationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How SearchResults are ordered. Valid values are Ascending or Descending. The default is Descending.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchOrder")]
    public SearchOrder? SearchOrder { get; init; }

    /// <summary>
    /// A list of filter objects.
    /// </summary>
    [JsonPropertyName("filters")]
    public required IReadOnlyList<AssociatedTranscriptFilter> Filters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of bot recommendations to return in each page of results. If there are fewer results than the max page size, only the actual number of results are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the response from the SearchAssociatedTranscriptsRequest operation contains more results than specified in the maxResults parameter, an index is returned in the response. Use that index in the nextIndex parameter to return the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextIndex")]
    public int? NextIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchAssociatedTranscriptsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BotId.ValueEquals(other.BotId)
            && BotVersion.ValueEquals(other.BotVersion)
            && LocaleId.ValueEquals(other.LocaleId)
            && BotRecommendationId.ValueEquals(other.BotRecommendationId)
            && SearchOrder.ValueEquals(other.SearchOrder)
            && Filters.ValueEquals(other.Filters)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextIndex.ValueEquals(other.NextIndex)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BotId);
        hash.AddValue(BotVersion);
        hash.AddValue(LocaleId);
        hash.AddValue(BotRecommendationId);
        hash.AddValue(SearchOrder);
        hash.AddValue(Filters);
        hash.AddValue(MaxResults);
        hash.AddValue(NextIndex);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
