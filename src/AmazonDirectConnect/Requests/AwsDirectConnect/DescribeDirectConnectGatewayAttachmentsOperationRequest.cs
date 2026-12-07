using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeDirectConnectGatewayAttachments operation.
/// </summary>
public sealed record DescribeDirectConnectGatewayAttachmentsOperationRequest
{
    public required XAmzTargetDescribeDirectConnectGatewayAttachments XAmzTarget { get; init; }
}
