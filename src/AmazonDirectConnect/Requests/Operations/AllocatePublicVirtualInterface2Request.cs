using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the AllocatePublicVirtualInterface2 operation.
/// </summary>
public sealed record AllocatePublicVirtualInterface2Request
{
    public required XAmzTargetAllocatePublicVirtualInterface XAmzTarget { get; init; }
}
