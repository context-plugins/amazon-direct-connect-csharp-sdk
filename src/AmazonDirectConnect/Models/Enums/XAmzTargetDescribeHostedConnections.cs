using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeHostedConnections>))]
public sealed class XAmzTargetDescribeHostedConnections : OpenStringEnum<XAmzTargetDescribeHostedConnections>
{
    private XAmzTargetDescribeHostedConnections(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeHostedConnections OvertureServiceDescribeHostedConnections = new(
        "OvertureService.DescribeHostedConnections");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeHostedConnections,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeHostedConnections => onOvertureServiceDescribeHostedConnections(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeHostedConnections, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeHostedConnections) onOvertureServiceDescribeHostedConnections();
        else otherwise(Value);
    }
}
