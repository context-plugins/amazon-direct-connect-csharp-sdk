using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AllocateTransitVirtualInterface operation.
/// </summary>
public sealed record AllocateTransitVirtualInterfaceOperationRequest
{
    public required XAmzTargetAllocateTransitVirtualInterface XAmzTarget { get; init; }
}
