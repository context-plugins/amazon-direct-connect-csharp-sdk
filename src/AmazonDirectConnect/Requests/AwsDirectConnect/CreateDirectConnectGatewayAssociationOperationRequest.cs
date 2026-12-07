using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateDirectConnectGatewayAssociation operation.
/// </summary>
public sealed record CreateDirectConnectGatewayAssociationOperationRequest
{
    public required XAmzTargetCreateDirectConnectGatewayAssociation XAmzTarget { get; init; }
}
