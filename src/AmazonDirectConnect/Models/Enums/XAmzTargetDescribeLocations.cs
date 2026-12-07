using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocations>))]
public sealed class XAmzTargetDescribeLocations : OpenStringEnum<XAmzTargetDescribeLocations>
{
    private XAmzTargetDescribeLocations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocations OvertureServiceDescribeLocations = new(
        "OvertureService.DescribeLocations");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeLocations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeLocations => onOvertureServiceDescribeLocations(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeLocations, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeLocations) onOvertureServiceDescribeLocations();
        else otherwise(Value);
    }
}
