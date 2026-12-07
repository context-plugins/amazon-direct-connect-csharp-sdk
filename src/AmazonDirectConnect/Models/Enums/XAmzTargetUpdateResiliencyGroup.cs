using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateResiliencyGroup>))]
public sealed class XAmzTargetUpdateResiliencyGroup : OpenStringEnum<XAmzTargetUpdateResiliencyGroup>
{
    private XAmzTargetUpdateResiliencyGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateResiliencyGroup OvertureServiceUpdateResiliencyGroup = new(
        "OvertureService.UpdateResiliencyGroup");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUpdateResiliencyGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceUpdateResiliencyGroup => onOvertureServiceUpdateResiliencyGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUpdateResiliencyGroup, Action<string> otherwise)
    {
        if (this == OvertureServiceUpdateResiliencyGroup) onOvertureServiceUpdateResiliencyGroup();
        else otherwise(Value);
    }
}
