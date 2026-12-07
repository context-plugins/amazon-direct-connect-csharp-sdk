using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the UpdateLag operation.
/// </summary>
public sealed record UpdateLagOperationRequest
{
    public required XAmzTargetUpdateLag XAmzTarget { get; init; }
}
