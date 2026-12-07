using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the DescribeVirtualInterfaces operation.
/// </summary>
public sealed record DescribeVirtualInterfacesOperationRequest
{
    public required XAmzTargetDescribeVirtualInterfaces XAmzTarget { get; init; }
}
