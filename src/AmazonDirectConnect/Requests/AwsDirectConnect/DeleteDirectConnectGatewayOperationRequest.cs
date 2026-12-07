using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DeleteDirectConnectGateway operation.
/// </summary>
public sealed record DeleteDirectConnectGatewayOperationRequest
{
    public required XAmzTargetDeleteDirectConnectGateway XAmzTarget { get; init; }
}
