using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConnections>))]
public sealed class XAmzTargetDescribeConnections : OpenStringEnum<XAmzTargetDescribeConnections>
{
    private XAmzTargetDescribeConnections(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConnections OvertureServiceDescribeConnections = new(
        "OvertureService.DescribeConnections");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeConnections,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeConnections => onOvertureServiceDescribeConnections(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeConnections, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeConnections) onOvertureServiceDescribeConnections();
        else otherwise(Value);
    }
}
