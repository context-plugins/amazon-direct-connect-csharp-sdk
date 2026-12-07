using AmazonDirectConnect.Core;
using AmazonDirectConnect.Core.Authentication;
using AmazonDirectConnect.Core.Authentication.ApiKey;

namespace AmazonDirectConnect;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDirectConnectClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DIRECT_CONNECT_SIGV4"));
    }
}
