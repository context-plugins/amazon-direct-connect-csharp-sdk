using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource OvertureServiceUntagResource = new("OvertureService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceUntagResource => onOvertureServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUntagResource, Action<string> otherwise)
    {
        if (this == OvertureServiceUntagResource) onOvertureServiceUntagResource();
        else otherwise(Value);
    }
}
