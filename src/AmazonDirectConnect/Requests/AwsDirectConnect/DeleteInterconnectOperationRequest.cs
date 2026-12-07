using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteInterconnect operation.
/// </summary>
public sealed record DeleteInterconnectOperationRequest
{
    public required XAmzTargetDeleteInterconnect XAmzTarget { get; init; }
}
