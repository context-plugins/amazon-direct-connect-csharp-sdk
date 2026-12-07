using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeTags operation.
/// </summary>
public sealed record DescribeTagsOperationRequest
{
    public required XAmzTargetDescribeTags XAmzTarget { get; init; }
}
