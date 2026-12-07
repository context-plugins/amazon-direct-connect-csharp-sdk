using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateBgpPeer>))]
public sealed class XAmzTargetCreateBgpPeer : OpenStringEnum<XAmzTargetCreateBgpPeer>
{
    private XAmzTargetCreateBgpPeer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateBgpPeer OvertureServiceCreateBgpPeer = new("OvertureService.CreateBGPPeer");

    public TResult Match<TResult>(Func<TResult> onOvertureServiceCreateBgpPeer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OvertureServiceCreateBgpPeer => onOvertureServiceCreateBgpPeer(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvertureServiceCreateBgpPeer, Action<string> otherwise)
    {
        if (this == OvertureServiceCreateBgpPeer) onOvertureServiceCreateBgpPeer();
        else otherwise(Value);
    }
}
