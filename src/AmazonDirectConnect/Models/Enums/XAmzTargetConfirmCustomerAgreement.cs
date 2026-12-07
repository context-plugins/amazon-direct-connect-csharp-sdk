using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmCustomerAgreement>))]
public sealed class XAmzTargetConfirmCustomerAgreement : OpenStringEnum<XAmzTargetConfirmCustomerAgreement>
{
    private XAmzTargetConfirmCustomerAgreement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmCustomerAgreement OvertureServiceConfirmCustomerAgreement = new(
        "OvertureService.ConfirmCustomerAgreement");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceConfirmCustomerAgreement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceConfirmCustomerAgreement => onOvertureServiceConfirmCustomerAgreement(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceConfirmCustomerAgreement, Action<string> otherwise)
    {
        if (this == OvertureServiceConfirmCustomerAgreement) onOvertureServiceConfirmCustomerAgreement();
        else otherwise(Value);
    }
}
