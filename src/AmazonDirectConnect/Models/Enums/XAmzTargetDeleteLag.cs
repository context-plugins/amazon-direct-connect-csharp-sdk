using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLag>))]
public sealed class XAmzTargetDeleteLag : OpenStringEnum<XAmzTargetDeleteLag>
{
    private XAmzTargetDeleteLag(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLag OvertureServiceDeleteLag = new("OvertureService.DeleteLag");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteLag, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDeleteLag => onOvertureServiceDeleteLag(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteLag, Action<string> otherwise)
    {
        if (this == OvertureServiceDeleteLag) onOvertureServiceDeleteLag();
        else otherwise(Value);
    }
}
