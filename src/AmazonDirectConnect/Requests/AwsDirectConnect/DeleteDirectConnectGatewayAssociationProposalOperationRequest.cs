using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteDirectConnectGatewayAssociationProposal operation.
/// </summary>
public sealed record DeleteDirectConnectGatewayAssociationProposalOperationRequest
{
    public required XAmzTargetDeleteDirectConnectGatewayAssociationProposal XAmzTarget { get; init; }
}
