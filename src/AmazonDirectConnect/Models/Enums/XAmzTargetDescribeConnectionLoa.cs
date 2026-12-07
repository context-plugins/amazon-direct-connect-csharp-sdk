using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConnectionLoa>))]
public sealed class XAmzTargetDescribeConnectionLoa : OpenStringEnum<XAmzTargetDescribeConnectionLoa>
{
    private XAmzTargetDescribeConnectionLoa(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConnectionLoa OvertureServiceDescribeConnectionLoa = new(
        "OvertureService.DescribeConnectionLoa");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeConnectionLoa,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeConnectionLoa => onOvertureServiceDescribeConnectionLoa(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeConnectionLoa, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeConnectionLoa) onOvertureServiceDescribeConnectionLoa();
        else otherwise(Value);
    }
}
