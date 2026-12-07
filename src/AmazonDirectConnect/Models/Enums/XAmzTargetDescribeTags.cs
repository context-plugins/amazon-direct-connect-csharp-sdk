using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTags>))]
public sealed class XAmzTargetDescribeTags : OpenStringEnum<XAmzTargetDescribeTags>
{
    private XAmzTargetDescribeTags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTags OvertureServiceDescribeTags = new("OvertureService.DescribeTags");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeTags => onOvertureServiceDescribeTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeTags, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeTags) onOvertureServiceDescribeTags();
        else otherwise(Value);
    }
}
