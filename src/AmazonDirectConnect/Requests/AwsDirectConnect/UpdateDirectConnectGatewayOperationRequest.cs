using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the UpdateDirectConnectGateway operation.
/// </summary>
public sealed record UpdateDirectConnectGatewayOperationRequest
{
    public required XAmzTargetUpdateDirectConnectGateway XAmzTarget { get; init; }
}
