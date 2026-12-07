using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmPublicVirtualInterface>))]
public sealed class XAmzTargetConfirmPublicVirtualInterface : OpenStringEnum<XAmzTargetConfirmPublicVirtualInterface>
{
    private XAmzTargetConfirmPublicVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmPublicVirtualInterface OvertureServiceConfirmPublicVirtualInterface = new(
        "OvertureService.ConfirmPublicVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceConfirmPublicVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceConfirmPublicVirtualInterface => onOvertureServiceConfirmPublicVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceConfirmPublicVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceConfirmPublicVirtualInterface) onOvertureServiceConfirmPublicVirtualInterface();
        else otherwise(Value);
    }
}
