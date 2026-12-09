using AmazonLex.Models;

namespace AmazonLex.Requests.Testsets;

/// <summary>
/// The inputs of the StartTestExecution2 operation.
/// </summary>
public sealed record StartTestExecution2Request
{
    public required string TestSetId { get; init; }

    public StartTestExecutionRequest? Body { get; init; }
}
