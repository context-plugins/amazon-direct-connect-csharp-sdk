using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeConnectionLoa operation.
/// </summary>
public sealed record DescribeConnectionLoaOperationRequest
{
    public required XAmzTargetDescribeConnectionLoa XAmzTarget { get; init; }
}
