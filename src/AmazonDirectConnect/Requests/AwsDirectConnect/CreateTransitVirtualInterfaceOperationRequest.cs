using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateTransitVirtualInterface operation.
/// </summary>
public sealed record CreateTransitVirtualInterfaceOperationRequest
{
    public required XAmzTargetCreateTransitVirtualInterface XAmzTarget { get; init; }
}
