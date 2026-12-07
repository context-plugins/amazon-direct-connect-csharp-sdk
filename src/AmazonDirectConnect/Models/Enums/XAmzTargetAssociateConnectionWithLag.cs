using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateConnectionWithLag>))]
public sealed class XAmzTargetAssociateConnectionWithLag : OpenStringEnum<XAmzTargetAssociateConnectionWithLag>
{
    private XAmzTargetAssociateConnectionWithLag(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateConnectionWithLag OvertureServiceAssociateConnectionWithLag = new(
        "OvertureService.AssociateConnectionWithLag");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceAssociateConnectionWithLag,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceAssociateConnectionWithLag => onOvertureServiceAssociateConnectionWithLag(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceAssociateConnectionWithLag, Action<string> otherwise)
    {
        if (this == OvertureServiceAssociateConnectionWithLag) onOvertureServiceAssociateConnectionWithLag();
        else otherwise(Value);
    }
}
