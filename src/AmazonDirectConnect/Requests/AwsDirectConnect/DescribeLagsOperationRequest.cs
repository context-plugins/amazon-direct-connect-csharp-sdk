using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeLags operation.
/// </summary>
public sealed record DescribeLagsOperationRequest
{
    public required XAmzTargetDescribeLags XAmzTarget { get; init; }
}
