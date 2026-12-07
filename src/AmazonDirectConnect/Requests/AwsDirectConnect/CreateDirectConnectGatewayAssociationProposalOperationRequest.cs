using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateDirectConnectGatewayAssociationProposal operation.
/// </summary>
public sealed record CreateDirectConnectGatewayAssociationProposalOperationRequest
{
    public required XAmzTargetCreateDirectConnectGatewayAssociationProposal XAmzTarget { get; init; }
}
