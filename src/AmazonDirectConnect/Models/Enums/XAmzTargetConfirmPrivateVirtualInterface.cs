using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmPrivateVirtualInterface>))]
public sealed class XAmzTargetConfirmPrivateVirtualInterface : OpenStringEnum<XAmzTargetConfirmPrivateVirtualInterface>
{
    private XAmzTargetConfirmPrivateVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmPrivateVirtualInterface OvertureServiceConfirmPrivateVirtualInterface = new(
        "OvertureService.ConfirmPrivateVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceConfirmPrivateVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceConfirmPrivateVirtualInterface => onOvertureServiceConfirmPrivateVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceConfirmPrivateVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceConfirmPrivateVirtualInterface) onOvertureServiceConfirmPrivateVirtualInterface();
        else otherwise(Value);
    }
}
