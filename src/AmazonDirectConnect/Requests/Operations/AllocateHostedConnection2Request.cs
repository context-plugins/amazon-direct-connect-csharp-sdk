using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the AllocateHostedConnection2 operation.
/// </summary>
public sealed record AllocateHostedConnection2Request
{
    public required XAmzTargetAllocateHostedConnection XAmzTarget { get; init; }
}
