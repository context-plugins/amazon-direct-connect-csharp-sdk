using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePrivateVirtualInterface>))]
public sealed class XAmzTargetCreatePrivateVirtualInterface : OpenStringEnum<XAmzTargetCreatePrivateVirtualInterface>
{
    private XAmzTargetCreatePrivateVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePrivateVirtualInterface OvertureServiceCreatePrivateVirtualInterface = new(
        "OvertureService.CreatePrivateVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreatePrivateVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceCreatePrivateVirtualInterface => onOvertureServiceCreatePrivateVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreatePrivateVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceCreatePrivateVirtualInterface) onOvertureServiceCreatePrivateVirtualInterface();
        else otherwise(Value);
    }
}
