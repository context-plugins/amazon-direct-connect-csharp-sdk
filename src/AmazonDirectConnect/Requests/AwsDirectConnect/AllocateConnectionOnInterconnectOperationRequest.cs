using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AllocateConnectionOnInterconnect operation.
/// </summary>
public sealed record AllocateConnectionOnInterconnectOperationRequest
{
    public required XAmzTargetAllocateConnectionOnInterconnect XAmzTarget { get; init; }
}
