using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteResiliencyGroup>))]
public sealed class XAmzTargetDeleteResiliencyGroup : OpenStringEnum<XAmzTargetDeleteResiliencyGroup>
{
    private XAmzTargetDeleteResiliencyGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteResiliencyGroup OvertureServiceDeleteResiliencyGroup = new(
        "OvertureService.DeleteResiliencyGroup");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteResiliencyGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDeleteResiliencyGroup => onOvertureServiceDeleteResiliencyGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteResiliencyGroup, Action<string> otherwise)
    {
        if (this == OvertureServiceDeleteResiliencyGroup) onOvertureServiceDeleteResiliencyGroup();
        else otherwise(Value);
    }
}
