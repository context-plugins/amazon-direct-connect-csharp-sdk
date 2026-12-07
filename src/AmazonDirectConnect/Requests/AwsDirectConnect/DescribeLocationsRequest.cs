using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeLocations operation.
/// </summary>
public sealed record DescribeLocationsRequest
{
    public required XAmzTargetDescribeLocations XAmzTarget { get; init; }
}
