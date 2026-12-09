using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The strategy used to merge existing bot or bot locale definitions with the imported definition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MergeStrategyImportSummary>))]
public sealed class MergeStrategyImportSummary : OpenStringEnum<MergeStrategyImportSummary>
{
    private MergeStrategyImportSummary(string value) : base(value)
    {
    }

    public static readonly MergeStrategyImportSummary Overwrite = new("Overwrite");

    public static readonly MergeStrategyImportSummary FailOnConflict = new("FailOnConflict");

    public static readonly MergeStrategyImportSummary Append = new("Append");

    public TResult Match<TResult>(Func<TResult> onOverwrite,
        Func<TResult> onFailOnConflict,
        Func<TResult> onAppend,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Overwrite => onOverwrite(),
            _ when this == FailOnConflict => onFailOnConflict(),
            _ when this == Append => onAppend(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverwrite, Action onFailOnConflict, Action onAppend, Action<string> otherwise)
    {
        if (this == Overwrite) onOverwrite();
        else if (this == FailOnConflict) onFailOnConflict();
        else if (this == Append) onAppend();
        else otherwise(Value);
    }
}
