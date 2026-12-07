using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the AssociateMacSecKey operation.
/// </summary>
public sealed record AssociateMacSecKeyOperationRequest
{
    public required XAmzTargetAssociateMacSecKey XAmzTarget { get; init; }
}
