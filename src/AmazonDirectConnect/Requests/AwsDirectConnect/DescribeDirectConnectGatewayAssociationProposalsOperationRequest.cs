using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeDirectConnectGatewayAssociationProposals operation.
/// </summary>
public sealed record DescribeDirectConnectGatewayAssociationProposalsOperationRequest
{
    public required XAmzTargetDescribeDirectConnectGatewayAssociationProposals XAmzTarget { get; init; }
}
