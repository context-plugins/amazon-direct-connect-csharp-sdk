using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeConnectionsOnInterconnect operation.
/// </summary>
public sealed record DescribeConnectionsOnInterconnectOperationRequest
{
    public required XAmzTargetDescribeConnectionsOnInterconnect XAmzTarget { get; init; }
}
