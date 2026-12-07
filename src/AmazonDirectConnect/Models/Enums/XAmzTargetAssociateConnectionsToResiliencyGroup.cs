using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateConnectionsToResiliencyGroup>))]
public sealed class XAmzTargetAssociateConnectionsToResiliencyGroup : OpenStringEnum<XAmzTargetAssociateConnectionsToResiliencyGroup>
{
    private XAmzTargetAssociateConnectionsToResiliencyGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateConnectionsToResiliencyGroup OvertureServiceAssociateConnectionsToResiliencyGroup = new(
        "OvertureService.AssociateConnectionsToResiliencyGroup");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAssociateConnectionsToResiliencyGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                OvertureServiceAssociateConnectionsToResiliencyGroup => onOvertureServiceAssociateConnectionsToResiliencyGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAssociateConnectionsToResiliencyGroup, Action<string> otherwise)
    {
        if (this ==
            OvertureServiceAssociateConnectionsToResiliencyGroup) onOvertureServiceAssociateConnectionsToResiliencyGroup();
        else otherwise(Value);
    }
}
