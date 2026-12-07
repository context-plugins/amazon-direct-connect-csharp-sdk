using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the UpdateVirtualInterfaceAttributes operation.
/// </summary>
public sealed record UpdateVirtualInterfaceAttributesOperationRequest
{
    public required XAmzTargetUpdateVirtualInterfaceAttributes XAmzTarget { get; init; }
}
