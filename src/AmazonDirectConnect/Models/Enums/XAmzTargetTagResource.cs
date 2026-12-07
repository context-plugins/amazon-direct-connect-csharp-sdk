using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource OvertureServiceTagResource = new("OvertureService.TagResource");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceTagResource => onOvertureServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceTagResource, Action<string> otherwise)
    {
        if (this == OvertureServiceTagResource) onOvertureServiceTagResource();
        else otherwise(Value);
    }
}
