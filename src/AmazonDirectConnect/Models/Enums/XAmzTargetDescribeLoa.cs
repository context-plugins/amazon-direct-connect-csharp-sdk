using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLoa>))]
public sealed class XAmzTargetDescribeLoa : OpenStringEnum<XAmzTargetDescribeLoa>
{
    private XAmzTargetDescribeLoa(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLoa OvertureServiceDescribeLoa = new("OvertureService.DescribeLoa");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDescribeLoa, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDescribeLoa => onOvertureServiceDescribeLoa(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDescribeLoa, Action<string> otherwise)
    {
        if (this == OvertureServiceDescribeLoa) onOvertureServiceDescribeLoa();
        else otherwise(Value);
    }
}
