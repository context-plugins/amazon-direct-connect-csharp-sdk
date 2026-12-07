using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AllocateHostedConnection operation.
/// </summary>
public sealed record AllocateHostedConnectionOperationRequest
{
    public required XAmzTargetAllocateHostedConnection XAmzTarget { get; init; }
}
