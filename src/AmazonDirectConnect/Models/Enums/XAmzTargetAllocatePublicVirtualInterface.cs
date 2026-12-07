using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAllocatePublicVirtualInterface>))]
public sealed class XAmzTargetAllocatePublicVirtualInterface : OpenStringEnum<XAmzTargetAllocatePublicVirtualInterface>
{
    private XAmzTargetAllocatePublicVirtualInterface(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAllocatePublicVirtualInterface OvertureServiceAllocatePublicVirtualInterface = new(
        "OvertureService.AllocatePublicVirtualInterface");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAllocatePublicVirtualInterface,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceAllocatePublicVirtualInterface => onOvertureServiceAllocatePublicVirtualInterface(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAllocatePublicVirtualInterface, Action<string> otherwise)
    {
        if (this == OvertureServiceAllocatePublicVirtualInterface) onOvertureServiceAllocatePublicVirtualInterface();
        else otherwise(Value);
    }
}
