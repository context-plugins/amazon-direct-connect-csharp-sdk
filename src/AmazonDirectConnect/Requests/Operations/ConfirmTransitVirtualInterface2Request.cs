using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmTransitVirtualInterface2 operation.
/// </summary>
public sealed record ConfirmTransitVirtualInterface2Request
{
    public required XAmzTargetConfirmTransitVirtualInterface XAmzTarget { get; init; }
}
