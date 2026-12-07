using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateLag>))]
public sealed class XAmzTargetCreateLag : OpenStringEnum<XAmzTargetCreateLag>
{
    private XAmzTargetCreateLag(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateLag OvertureServiceCreateLag = new("OvertureService.CreateLag");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateLag, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceCreateLag => onOvertureServiceCreateLag(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateLag, Action<string> otherwise)
    {
        if (this == OvertureServiceCreateLag) onOvertureServiceCreateLag();
        else otherwise(Value);
    }
}
