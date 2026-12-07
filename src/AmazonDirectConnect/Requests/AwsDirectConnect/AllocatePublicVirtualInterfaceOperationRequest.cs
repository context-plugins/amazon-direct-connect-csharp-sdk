using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AllocatePublicVirtualInterface operation.
/// </summary>
public sealed record AllocatePublicVirtualInterfaceOperationRequest
{
    public required XAmzTargetAllocatePublicVirtualInterface XAmzTarget { get; init; }
}
