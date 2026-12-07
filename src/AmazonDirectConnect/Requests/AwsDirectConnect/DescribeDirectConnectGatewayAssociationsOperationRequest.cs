using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeDirectConnectGatewayAssociations operation.
/// </summary>
public sealed record DescribeDirectConnectGatewayAssociationsOperationRequest
{
    public required XAmzTargetDescribeDirectConnectGatewayAssociations XAmzTarget { get; init; }
}
