using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The status of the export. IN_PROGRESS - The export is in progress. READY - The export is complete. FAILED - The export could not be completed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExportStatusGetExportResponse>))]
public sealed class ExportStatusGetExportResponse : OpenStringEnum<ExportStatusGetExportResponse>
{
    private ExportStatusGetExportResponse(string value) : base(value)
    {
    }

    public static readonly ExportStatusGetExportResponse InProgress = new("IN_PROGRESS");

    public static readonly ExportStatusGetExportResponse Ready = new("READY");

    public static readonly ExportStatusGetExportResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onReady, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
