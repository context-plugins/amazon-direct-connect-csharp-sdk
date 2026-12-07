using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLag>))]
public sealed class XAmzTargetUpdateLag : OpenStringEnum<XAmzTargetUpdateLag>
{
    private XAmzTargetUpdateLag(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLag OvertureServiceUpdateLag = new("OvertureService.UpdateLag");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceUpdateLag, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceUpdateLag => onOvertureServiceUpdateLag(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceUpdateLag, Action<string> otherwise)
    {
        if (this == OvertureServiceUpdateLag) onOvertureServiceUpdateLag();
        else otherwise(Value);
    }
}
