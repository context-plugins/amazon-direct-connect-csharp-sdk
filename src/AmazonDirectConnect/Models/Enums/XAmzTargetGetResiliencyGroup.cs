using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetResiliencyGroup>))]
public sealed class XAmzTargetGetResiliencyGroup : OpenStringEnum<XAmzTargetGetResiliencyGroup>
{
    private XAmzTargetGetResiliencyGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetResiliencyGroup OvertureServiceGetResiliencyGroup = new(
        "OvertureService.GetResiliencyGroup");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceGetResiliencyGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceGetResiliencyGroup => onOvertureServiceGetResiliencyGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceGetResiliencyGroup, Action<string> otherwise)
    {
        if (this == OvertureServiceGetResiliencyGroup) onOvertureServiceGetResiliencyGroup();
        else otherwise(Value);
    }
}
