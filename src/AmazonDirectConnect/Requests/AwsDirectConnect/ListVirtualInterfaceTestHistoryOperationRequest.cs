using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the ListVirtualInterfaceTestHistory operation.
/// </summary>
public sealed record ListVirtualInterfaceTestHistoryOperationRequest
{
    public required XAmzTargetListVirtualInterfaceTestHistory XAmzTarget { get; init; }
}
