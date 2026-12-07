using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteBgpPeer>))]
public sealed class XAmzTargetDeleteBgpPeer : OpenStringEnum<XAmzTargetDeleteBgpPeer>
{
    private XAmzTargetDeleteBgpPeer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteBgpPeer OvertureServiceDeleteBgpPeer = new("OvertureService.DeleteBGPPeer");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceDeleteBgpPeer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceDeleteBgpPeer => onOvertureServiceDeleteBgpPeer(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceDeleteBgpPeer, Action<string> otherwise)
    {
        if (this == OvertureServiceDeleteBgpPeer) onOvertureServiceDeleteBgpPeer();
        else otherwise(Value);
    }
}
