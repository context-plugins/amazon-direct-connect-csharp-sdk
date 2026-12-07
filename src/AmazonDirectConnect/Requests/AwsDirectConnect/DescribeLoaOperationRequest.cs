using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeLoa operation.
/// </summary>
public sealed record DescribeLoaOperationRequest
{
    public required XAmzTargetDescribeLoa XAmzTarget { get; init; }
}
