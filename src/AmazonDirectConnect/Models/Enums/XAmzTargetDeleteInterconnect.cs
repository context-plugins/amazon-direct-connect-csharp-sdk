using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteInterconnect>))]
public sealed class XAmzTargetDeleteInterconnect : OpenStringEnum<XAmzTargetDeleteInterconnect>
{
    private XAmzTargetDeleteInterconnect(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteInterconnect OvertureServiceDeleteInterconnect = new(
        "OvertureService.DeleteInterconnect");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteInterconnect, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDeleteInterconnect => onOvertureServiceDeleteInterconnect(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteInterconnect, Action<string> otherwise)
    {
        if (this == OvertureServiceDeleteInterconnect) onOvertureServiceDeleteInterconnect();
        else otherwise(Value);
    }
}
