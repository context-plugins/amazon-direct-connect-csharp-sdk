using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeVirtualInterfaces>))]
public sealed class XAmzTargetDescribeVirtualInterfaces : OpenStringEnum<XAmzTargetDescribeVirtualInterfaces>
{
    private XAmzTargetDescribeVirtualInterfaces(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeVirtualInterfaces OvertureServiceDescribeVirtualInterfaces = new(
        "OvertureService.DescribeVirtualInterfaces");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeVirtualInterfaces,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeVirtualInterfaces => onOvertureServiceDescribeVirtualInterfaces(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeVirtualInterfaces, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeVirtualInterfaces) onOvertureServiceDescribeVirtualInterfaces();
        else otherwise(Value);
    }
}
