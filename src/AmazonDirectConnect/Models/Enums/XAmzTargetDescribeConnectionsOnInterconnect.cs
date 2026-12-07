using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConnectionsOnInterconnect>))]
public sealed class XAmzTargetDescribeConnectionsOnInterconnect : OpenStringEnum<XAmzTargetDescribeConnectionsOnInterconnect>
{
    private XAmzTargetDescribeConnectionsOnInterconnect(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConnectionsOnInterconnect OvertureServiceDescribeConnectionsOnInterconnect = new(
        "OvertureService.DescribeConnectionsOnInterconnect");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeConnectionsOnInterconnect,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceDescribeConnectionsOnInterconnect => onOvertureServiceDescribeConnectionsOnInterconnect(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeConnectionsOnInterconnect, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceDescribeConnectionsOnInterconnect) onOvertureServiceDescribeConnectionsOnInterconnect();
        else otherwise(Value);
    }
}
