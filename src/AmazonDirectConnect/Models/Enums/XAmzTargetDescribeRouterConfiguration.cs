using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRouterConfiguration>))]
public sealed class XAmzTargetDescribeRouterConfiguration : OpenStringEnum<XAmzTargetDescribeRouterConfiguration>
{
    private XAmzTargetDescribeRouterConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRouterConfiguration OvertureServiceDescribeRouterConfiguration = new(
        "OvertureService.DescribeRouterConfiguration");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeRouterConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeRouterConfiguration => onOvertureServiceDescribeRouterConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeRouterConfiguration, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeRouterConfiguration) onOvertureServiceDescribeRouterConfiguration();
        else otherwise(Value);
    }
}
