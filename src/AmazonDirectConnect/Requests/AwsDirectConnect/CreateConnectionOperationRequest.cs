using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateConnection operation.
/// </summary>
public sealed record CreateConnectionOperationRequest
{
    public required XAmzTargetCreateConnection XAmzTarget { get; init; }
}
