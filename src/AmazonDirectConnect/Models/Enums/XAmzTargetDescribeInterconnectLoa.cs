using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeInterconnectLoa>))]
public sealed class XAmzTargetDescribeInterconnectLoa : OpenStringEnum<XAmzTargetDescribeInterconnectLoa>
{
    private XAmzTargetDescribeInterconnectLoa(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeInterconnectLoa OvertureServiceDescribeInterconnectLoa = new(
        "OvertureService.DescribeInterconnectLoa");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeInterconnectLoa,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeInterconnectLoa => onOvertureServiceDescribeInterconnectLoa(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeInterconnectLoa, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeInterconnectLoa) onOvertureServiceDescribeInterconnectLoa();
        else otherwise(Value);
    }
}
