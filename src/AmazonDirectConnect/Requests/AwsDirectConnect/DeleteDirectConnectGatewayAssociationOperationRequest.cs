using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteDirectConnectGatewayAssociation operation.
/// </summary>
public sealed record DeleteDirectConnectGatewayAssociationOperationRequest
{
    public required XAmzTargetDeleteDirectConnectGatewayAssociation XAmzTarget { get; init; }
}
