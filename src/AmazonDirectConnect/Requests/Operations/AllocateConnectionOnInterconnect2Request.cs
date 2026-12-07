using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the AllocateConnectionOnInterconnect2 operation.
/// </summary>
public sealed record AllocateConnectionOnInterconnect2Request
{
    public required XAmzTargetAllocateConnectionOnInterconnect XAmzTarget { get; init; }
}
