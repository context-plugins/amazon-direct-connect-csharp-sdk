using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmPrivateVirtualInterface2 operation.
/// </summary>
public sealed record ConfirmPrivateVirtualInterface2Request
{
    public required XAmzTargetConfirmPrivateVirtualInterface XAmzTarget { get; init; }
}
