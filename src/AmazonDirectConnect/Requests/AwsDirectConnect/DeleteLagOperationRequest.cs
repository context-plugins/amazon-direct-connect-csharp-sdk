using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteLag operation.
/// </summary>
public sealed record DeleteLagOperationRequest
{
    public required XAmzTargetDeleteLag XAmzTarget { get; init; }
}
