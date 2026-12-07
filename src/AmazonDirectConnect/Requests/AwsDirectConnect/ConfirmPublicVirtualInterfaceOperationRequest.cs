using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the ConfirmPublicVirtualInterface operation.
/// </summary>
public sealed record ConfirmPublicVirtualInterfaceOperationRequest
{
    public required XAmzTargetConfirmPublicVirtualInterface XAmzTarget { get; init; }
}
