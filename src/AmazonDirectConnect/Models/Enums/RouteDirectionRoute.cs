using System;
using System.Text.Json.Serialization;
using AmazonDirectConnect.Core.Enum;

namespace AmazonDirectConnect.Models.Enums;

/// <summary>
/// The direction of the route. The valid values are accepted (received from the customer network) and advertised (advertised to the customer network).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouteDirectionRoute>))]
public sealed class RouteDirectionRoute : OpenStringEnum<RouteDirectionRoute>
{
    private RouteDirectionRoute(string value) : base(value)
    {
    }

    public static readonly RouteDirectionRoute Accepted = new("accepted");

    public static readonly RouteDirectionRoute Advertised = new("advertised");

    public TResult Match<TResult>(Func<TResult> onAccepted,
        Func<TResult> onAdvertised,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accepted => onAccepted(),
            _ when this == Advertised => onAdvertised(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccepted, Action onAdvertised, Action<string> otherwise)
    {
        if (this == Accepted) onAccepted();
        else if (this == Advertised) onAdvertised();
        else otherwise(Value);
    }
}
