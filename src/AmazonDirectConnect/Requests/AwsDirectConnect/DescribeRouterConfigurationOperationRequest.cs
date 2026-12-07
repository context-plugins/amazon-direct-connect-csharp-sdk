using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeRouterConfiguration operation.
/// </summary>
public sealed record DescribeRouterConfigurationOperationRequest
{
    public required XAmzTargetDescribeRouterConfiguration XAmzTarget { get; init; }
}
