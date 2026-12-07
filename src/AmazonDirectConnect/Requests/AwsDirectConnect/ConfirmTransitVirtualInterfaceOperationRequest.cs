using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the ConfirmTransitVirtualInterface operation.
/// </summary>
public sealed record ConfirmTransitVirtualInterfaceOperationRequest
{
    public required XAmzTargetConfirmTransitVirtualInterface XAmzTarget { get; init; }
}
