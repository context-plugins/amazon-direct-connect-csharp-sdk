using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListResiliencyGroups>))]
public sealed class XAmzTargetListResiliencyGroups : OpenStringEnum<XAmzTargetListResiliencyGroups>
{
    private XAmzTargetListResiliencyGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListResiliencyGroups OvertureServiceListResiliencyGroups = new(
        "OvertureService.ListResiliencyGroups");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceListResiliencyGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceListResiliencyGroups => onOvertureServiceListResiliencyGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceListResiliencyGroups, Action<string> otherwise)
    {
        if (this == OvertureServiceListResiliencyGroups) onOvertureServiceListResiliencyGroups();
        else otherwise(Value);
    }
}
