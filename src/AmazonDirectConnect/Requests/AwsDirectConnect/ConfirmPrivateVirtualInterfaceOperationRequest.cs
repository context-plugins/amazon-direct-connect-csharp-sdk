using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the ConfirmPrivateVirtualInterface operation.
/// </summary>
public sealed record ConfirmPrivateVirtualInterfaceOperationRequest
{
    public required XAmzTargetConfirmPrivateVirtualInterface XAmzTarget { get; init; }
}
