using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the StartBgpFailoverTest operation.
/// </summary>
public sealed record StartBgpFailoverTestOperationRequest
{
    public required XAmzTargetStartBgpFailoverTest XAmzTarget { get; init; }
}
