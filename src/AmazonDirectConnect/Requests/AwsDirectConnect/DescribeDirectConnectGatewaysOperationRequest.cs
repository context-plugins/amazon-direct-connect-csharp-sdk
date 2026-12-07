using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeDirectConnectGateways operation.
/// </summary>
public sealed record DescribeDirectConnectGatewaysOperationRequest
{
    public required XAmzTargetDescribeDirectConnectGateways XAmzTarget { get; init; }
}
