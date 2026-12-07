using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAllocateConnectionOnInterconnect>))]
public sealed class XAmzTargetAllocateConnectionOnInterconnect : OpenStringEnum<XAmzTargetAllocateConnectionOnInterconnect>
{
    private XAmzTargetAllocateConnectionOnInterconnect(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAllocateConnectionOnInterconnect OvertureServiceAllocateConnectionOnInterconnect = new(
        "OvertureService.AllocateConnectionOnInterconnect");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAllocateConnectionOnInterconnect,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceAllocateConnectionOnInterconnect => onOvertureServiceAllocateConnectionOnInterconnect(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAllocateConnectionOnInterconnect, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceAllocateConnectionOnInterconnect) onOvertureServiceAllocateConnectionOnInterconnect();
        else otherwise(Value);
    }
}
