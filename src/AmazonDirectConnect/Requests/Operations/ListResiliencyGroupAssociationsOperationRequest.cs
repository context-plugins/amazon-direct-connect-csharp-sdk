using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListResiliencyGroupAssociations operation.
/// </summary>
public sealed record ListResiliencyGroupAssociationsOperationRequest
{
    public required XAmzTargetListResiliencyGroupAssociations XAmzTarget { get; init; }
}
