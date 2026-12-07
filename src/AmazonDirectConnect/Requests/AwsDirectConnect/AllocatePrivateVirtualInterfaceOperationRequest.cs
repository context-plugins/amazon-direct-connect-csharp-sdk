using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AllocatePrivateVirtualInterface operation.
/// </summary>
public sealed record AllocatePrivateVirtualInterfaceOperationRequest
{
    public required XAmzTargetAllocatePrivateVirtualInterface XAmzTarget { get; init; }
}
