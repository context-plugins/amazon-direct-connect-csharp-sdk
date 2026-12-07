using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeInterconnectLoa operation.
/// </summary>
public sealed record DescribeInterconnectLoaOperationRequest
{
    public required XAmzTargetDescribeInterconnectLoa XAmzTarget { get; init; }
}
