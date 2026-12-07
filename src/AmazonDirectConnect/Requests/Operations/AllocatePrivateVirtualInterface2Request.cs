using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the AllocatePrivateVirtualInterface2 operation.
/// </summary>
public sealed record AllocatePrivateVirtualInterface2Request
{
    public required XAmzTargetAllocatePrivateVirtualInterface XAmzTarget { get; init; }
}
