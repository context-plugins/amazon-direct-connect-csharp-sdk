using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCustomerMetadata>))]
public sealed class XAmzTargetDescribeCustomerMetadata : OpenStringEnum<XAmzTargetDescribeCustomerMetadata>
{
    private XAmzTargetDescribeCustomerMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCustomerMetadata OvertureServiceDescribeCustomerMetadata = new(
        "OvertureService.DescribeCustomerMetadata");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeCustomerMetadata,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeCustomerMetadata => onOvertureServiceDescribeCustomerMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeCustomerMetadata, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeCustomerMetadata) onOvertureServiceDescribeCustomerMetadata();
        else otherwise(Value);
    }
}
