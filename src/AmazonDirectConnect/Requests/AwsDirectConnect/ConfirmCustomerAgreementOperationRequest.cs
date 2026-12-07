using AmazonDirectConnect.Models.Enums;

namespace AmazonDirectConnect.Requests.AwsDirectConnect;

/// <summary>
/// The inputs of the ConfirmCustomerAgreement operation.
/// </summary>
public sealed record ConfirmCustomerAgreementOperationRequest
{
    public required XAmzTargetConfirmCustomerAgreement XAmzTarget { get; init; }
}
