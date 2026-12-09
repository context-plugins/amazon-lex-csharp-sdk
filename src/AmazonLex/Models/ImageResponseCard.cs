using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLex.Core.Extensions;
using AmazonLex.Core.Models;

namespace AmazonLex.Models;

public record ImageResponseCard
{
    /// <summary>
    /// The title to display on the response card. The format of the title is determined by the platform displaying the response card.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subtitle to display on the response card. The format of the subtitle is determined by the platform displaying the response card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; init; }

    /// <summary>
    /// The URL of an image to display on the response card. The image URL must be publicly available so that the platform displaying the response card has access to the image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// A list of buttons that should be displayed on the response card. The arrangement of the buttons is determined by the platform that displays the button.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buttons")]
    public IReadOnlyList<Button>? Buttons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageResponseCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Subtitle.ValueEquals(other.Subtitle)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && Buttons.ValueEquals(other.Buttons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Subtitle);
        hash.AddValue(ImageUrl);
        hash.AddValue(Buttons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
