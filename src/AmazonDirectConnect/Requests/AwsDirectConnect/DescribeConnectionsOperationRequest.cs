using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeConnections operation.
/// </summary>
public sealed record DescribeConnectionsOperationRequest
{
    public required XAmzTargetDescribeConnections XAmzTarget { get; init; }
}
