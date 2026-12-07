using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AssociateVirtualInterface operation.
/// </summary>
public sealed record AssociateVirtualInterfaceOperationRequest
{
    public required XAmzTargetAssociateVirtualInterface XAmzTarget { get; init; }
}
