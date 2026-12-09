using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// Specifies whether the data used for the test execution is written or spoken.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TestExecutionModalityTestExecutionSummary>))]
public sealed class TestExecutionModalityTestExecutionSummary : OpenStringEnum<TestExecutionModalityTestExecutionSummary>
{
    private TestExecutionModalityTestExecutionSummary(string value) : base(value)
    {
    }

    public static readonly TestExecutionModalityTestExecutionSummary Text = new("Text");

    public static readonly TestExecutionModalityTestExecutionSummary Audio = new("Audio");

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
