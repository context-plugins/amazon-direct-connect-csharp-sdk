using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeVirtualGateways operation.
/// </summary>
public sealed record DescribeVirtualGatewaysRequest
{
    public required XAmzTargetDescribeVirtualGateways XAmzTarget { get; init; }
}
