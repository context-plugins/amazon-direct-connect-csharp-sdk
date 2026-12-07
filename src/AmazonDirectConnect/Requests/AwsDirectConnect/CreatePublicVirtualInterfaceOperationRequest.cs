using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreatePublicVirtualInterface operation.
/// </summary>
public sealed record CreatePublicVirtualInterfaceOperationRequest
{
    public required XAmzTargetCreatePublicVirtualInterface XAmzTarget { get; init; }
}
