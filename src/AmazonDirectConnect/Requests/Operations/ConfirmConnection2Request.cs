using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmConnection2 operation.
/// </summary>
public sealed record ConfirmConnection2Request
{
    public required XAmzTargetConfirmConnection XAmzTarget { get; init; }
}
