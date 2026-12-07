using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the AllocateTransitVirtualInterface2 operation.
/// </summary>
public sealed record AllocateTransitVirtualInterface2Request
{
    public required XAmzTargetAllocateTransitVirtualInterface XAmzTarget { get; init; }
}
