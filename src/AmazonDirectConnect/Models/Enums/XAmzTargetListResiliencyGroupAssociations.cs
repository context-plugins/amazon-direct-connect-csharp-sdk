using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListResiliencyGroupAssociations>))]
public sealed class XAmzTargetListResiliencyGroupAssociations : OpenStringEnum<XAmzTargetListResiliencyGroupAssociations>
{
    private XAmzTargetListResiliencyGroupAssociations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListResiliencyGroupAssociations OvertureServiceListResiliencyGroupAssociations = new(
        "OvertureService.ListResiliencyGroupAssociations");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceListResiliencyGroupAssociations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceListResiliencyGroupAssociations => onOvertureServiceListResiliencyGroupAssociations(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceListResiliencyGroupAssociations, Action<string> otherwise)
    {
        if (this == OvertureServiceListResiliencyGroupAssociations) onOvertureServiceListResiliencyGroupAssociations();
        else otherwise(Value);
    }
}
