using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeHostedConnections operation.
/// </summary>
public sealed record DescribeHostedConnectionsOperationRequest
{
    public required XAmzTargetDescribeHostedConnections XAmzTarget { get; init; }
}
