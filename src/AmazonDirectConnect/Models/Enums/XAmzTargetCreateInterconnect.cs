using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateInterconnect>))]
public sealed class XAmzTargetCreateInterconnect : OpenStringEnum<XAmzTargetCreateInterconnect>
{
    private XAmzTargetCreateInterconnect(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateInterconnect OvertureServiceCreateInterconnect = new(
        "OvertureService.CreateInterconnect");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateInterconnect, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceCreateInterconnect => onOvertureServiceCreateInterconnect(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateInterconnect, Action<string> otherwise)
    {
        if (this == OvertureServiceCreateInterconnect) onOvertureServiceCreateInterconnect();
        else otherwise(Value);
    }
}
