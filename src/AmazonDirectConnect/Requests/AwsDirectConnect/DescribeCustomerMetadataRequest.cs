using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeCustomerMetadata operation.
/// </summary>
public sealed record DescribeCustomerMetadataRequest
{
    public required XAmzTargetDescribeCustomerMetadata XAmzTarget { get; init; }
}
