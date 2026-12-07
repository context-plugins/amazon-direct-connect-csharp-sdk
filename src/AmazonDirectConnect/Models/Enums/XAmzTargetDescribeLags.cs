using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLags>))]
public sealed class XAmzTargetDescribeLags : OpenStringEnum<XAmzTargetDescribeLags>
{
    private XAmzTargetDescribeLags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLags OvertureServiceDescribeLags = new("OvertureService.DescribeLags");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeLags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeLags => onOvertureServiceDescribeLags(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeLags, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeLags) onOvertureServiceDescribeLags();
        else otherwise(Value);
    }
}
