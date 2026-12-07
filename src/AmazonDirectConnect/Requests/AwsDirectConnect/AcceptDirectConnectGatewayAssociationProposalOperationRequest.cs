using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AcceptDirectConnectGatewayAssociationProposal operation.
/// </summary>
public sealed record AcceptDirectConnectGatewayAssociationProposalOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
