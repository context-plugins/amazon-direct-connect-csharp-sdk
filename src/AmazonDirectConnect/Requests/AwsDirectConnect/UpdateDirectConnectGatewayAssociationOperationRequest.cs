using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the UpdateDirectConnectGatewayAssociation operation.
/// </summary>
public sealed record UpdateDirectConnectGatewayAssociationOperationRequest
{
    public required XAmzTargetUpdateDirectConnectGatewayAssociation XAmzTarget { get; init; }
}
