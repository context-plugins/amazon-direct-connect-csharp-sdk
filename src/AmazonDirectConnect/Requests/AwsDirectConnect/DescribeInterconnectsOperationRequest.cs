using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeInterconnects operation.
/// </summary>
public sealed record DescribeInterconnectsOperationRequest
{
    public required XAmzTargetDescribeInterconnects XAmzTarget { get; init; }
}
