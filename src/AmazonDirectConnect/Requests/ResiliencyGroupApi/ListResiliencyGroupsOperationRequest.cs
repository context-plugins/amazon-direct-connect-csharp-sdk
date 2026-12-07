using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.ResiliencyGroupApi;

/// <summary>
/// The inputs of the ListResiliencyGroups operation.
/// </summary>
public sealed record ListResiliencyGroupsOperationRequest
{
    public required XAmzTargetListResiliencyGroups XAmzTarget { get; init; }
}
