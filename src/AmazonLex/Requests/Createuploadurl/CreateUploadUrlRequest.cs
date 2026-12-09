using System.Collections.Generic;
using System.Text.Json;

namespace AmazonLex.Requests.Createuploadurl;

/// <summary>
/// The inputs of the CreateUploadUrl operation.
/// </summary>
public sealed record CreateUploadUrlRequest
{
    public IReadOnlyDictionary<string, JsonElement>? Body { get; init; }
}
