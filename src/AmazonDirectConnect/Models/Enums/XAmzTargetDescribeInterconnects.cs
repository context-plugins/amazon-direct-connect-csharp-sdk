using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeInterconnects>))]
public sealed class XAmzTargetDescribeInterconnects : OpenStringEnum<XAmzTargetDescribeInterconnects>
{
    private XAmzTargetDescribeInterconnects(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeInterconnects OvertureServiceDescribeInterconnects = new(
        "OvertureService.DescribeInterconnects");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeInterconnects,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeInterconnects => onOvertureServiceDescribeInterconnects(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeInterconnects, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeInterconnects) onOvertureServiceDescribeInterconnects();
        else otherwise(Value);
    }
}
