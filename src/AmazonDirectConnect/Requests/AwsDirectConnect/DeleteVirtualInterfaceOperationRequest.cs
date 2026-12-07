using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteVirtualInterface operation.
/// </summary>
public sealed record DeleteVirtualInterfaceOperationRequest
{
    public required XAmzTargetDeleteVirtualInterface XAmzTarget { get; init; }
}
