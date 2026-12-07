using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteConnection operation.
/// </summary>
public sealed record DeleteConnectionOperationRequest
{
    public required XAmzTargetDeleteConnection XAmzTarget { get; init; }
}
