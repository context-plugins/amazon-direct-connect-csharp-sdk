using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the UpdateConnection operation.
/// </summary>
public sealed record UpdateConnectionOperationRequest
{
    public required XAmzTargetUpdateConnection XAmzTarget { get; init; }
}
