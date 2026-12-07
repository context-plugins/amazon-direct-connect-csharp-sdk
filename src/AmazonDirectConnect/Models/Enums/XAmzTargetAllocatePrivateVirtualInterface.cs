using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAllocatePrivateVirtualInterface>))]
public sealed class XAmzTargetAllocatePrivateVirtualInterface : OpenStringEnum<XAmzTargetAllocatePrivateVirtualInterface>
{
    private XAmzTargetAllocatePrivateVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAllocatePrivateVirtualInterface OvertureServiceAllocatePrivateVirtualInterface = new(
        "OvertureService.AllocatePrivateVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAllocatePrivateVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceAllocatePrivateVirtualInterface => onOvertureServiceAllocatePrivateVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAllocatePrivateVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceAllocatePrivateVirtualInterface) onOvertureServiceAllocatePrivateVirtualInterface();
        else otherwise(Value);
    }
}
