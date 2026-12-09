using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// Indicates whether audio or text is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TestExecutionModalityVariantXglcjy>))]
public sealed class TestExecutionModalityVariantXglcjy : OpenStringEnum<TestExecutionModalityVariantXglcjy>
{
    private TestExecutionModalityVariantXglcjy(string value) : base(value)
    {
    }

    public static readonly TestExecutionModalityVariantXglcjy Text = new("Text");

    public static readonly TestExecutionModalityVariantXglcjy Audio = new("Audio");

    public TResult Match<TResult>(Func<TResult> onText, Func<TResult> onAudio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Audio => onAudio(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onAudio, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Audio) onAudio();
        else otherwise(Value);
    }
}
