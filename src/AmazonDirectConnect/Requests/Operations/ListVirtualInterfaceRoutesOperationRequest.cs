using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListVirtualInterfaceRoutes operation.
/// </summary>
public sealed record ListVirtualInterfaceRoutesOperationRequest
{
    public required XAmzTargetListVirtualInterfaceRoutes XAmzTarget { get; init; }
}
