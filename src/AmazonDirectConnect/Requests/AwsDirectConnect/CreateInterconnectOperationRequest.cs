using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateInterconnect operation.
/// </summary>
public sealed record CreateInterconnectOperationRequest
{
    public required XAmzTargetCreateInterconnect XAmzTarget { get; init; }
}
