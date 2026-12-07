using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreatePrivateVirtualInterface operation.
/// </summary>
public sealed record CreatePrivateVirtualInterfaceOperationRequest
{
    public required XAmzTargetCreatePrivateVirtualInterface XAmzTarget { get; init; }
}
