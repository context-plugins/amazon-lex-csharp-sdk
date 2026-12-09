using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The current status of the import. When the status is Complete the bot, bot alias, or custom vocabulary is ready to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImportStatusStartImportResponse>))]
public sealed class ImportStatusStartImportResponse : OpenStringEnum<ImportStatusStartImportResponse>
{
    private ImportStatusStartImportResponse(string value) : base(value)
    {
    }

    public static readonly ImportStatusStartImportResponse InProgress = new("InProgress");

    public static readonly ImportStatusStartImportResponse Completed = new("Completed");

    public static readonly ImportStatusStartImportResponse Failed = new("Failed");

    public static readonly ImportStatusStartImportResponse Deleting = new("Deleting");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
