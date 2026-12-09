using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The strategy to use when there is a name conflict between the imported resource and an existing resource. When the merge strategy is FailOnConflict existing resources are not overwritten and the import fails.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MergeStrategyStartImportRequest>))]
public sealed class MergeStrategyStartImportRequest : OpenStringEnum<MergeStrategyStartImportRequest>
{
    private MergeStrategyStartImportRequest(string value) : base(value)
    {
    }

    public static readonly MergeStrategyStartImportRequest Overwrite = new("Overwrite");

    public static readonly MergeStrategyStartImportRequest FailOnConflict = new("FailOnConflict");

    public static readonly MergeStrategyStartImportRequest Append = new("Append");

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
