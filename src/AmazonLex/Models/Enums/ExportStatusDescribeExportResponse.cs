using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The status of the export. When the status is Complete the export archive file is available for download.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExportStatusDescribeExportResponse>))]
public sealed class ExportStatusDescribeExportResponse : OpenStringEnum<ExportStatusDescribeExportResponse>
{
    private ExportStatusDescribeExportResponse(string value) : base(value)
    {
    }

    public static readonly ExportStatusDescribeExportResponse InProgress = new("InProgress");

    public static readonly ExportStatusDescribeExportResponse Completed = new("Completed");

    public static readonly ExportStatusDescribeExportResponse Failed = new("Failed");

    public static readonly ExportStatusDescribeExportResponse Deleting = new("Deleting");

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
