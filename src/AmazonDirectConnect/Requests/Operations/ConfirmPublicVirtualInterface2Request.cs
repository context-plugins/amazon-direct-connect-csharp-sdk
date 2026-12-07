using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmPublicVirtualInterface2 operation.
/// </summary>
public sealed record ConfirmPublicVirtualInterface2Request
{
    public required XAmzTargetConfirmPublicVirtualInterface XAmzTarget { get; init; }
}
