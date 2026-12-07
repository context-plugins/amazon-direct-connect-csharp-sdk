using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the ConfirmConnection operation.
/// </summary>
public sealed record ConfirmConnectionOperationRequest
{
    public required XAmzTargetConfirmConnection XAmzTarget { get; init; }
}
