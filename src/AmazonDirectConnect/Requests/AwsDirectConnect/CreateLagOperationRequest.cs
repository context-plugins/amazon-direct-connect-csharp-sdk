using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateLag operation.
/// </summary>
public sealed record CreateLagOperationRequest
{
    public required XAmzTargetCreateLag XAmzTarget { get; init; }
}
