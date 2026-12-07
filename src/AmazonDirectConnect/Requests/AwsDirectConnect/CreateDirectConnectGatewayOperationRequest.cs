using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the CreateDirectConnectGateway operation.
/// </summary>
public sealed record CreateDirectConnectGatewayOperationRequest
{
    public required XAmzTargetCreateDirectConnectGateway XAmzTarget { get; init; }
}
