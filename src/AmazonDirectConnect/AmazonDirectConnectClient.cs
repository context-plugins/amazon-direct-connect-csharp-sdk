using System.Net.Http;
using AmazonDirectConnect.Api;
using AmazonDirectConnect.Core;
using AmazonDirectConnect.Core.Configuration;
using AmazonDirectConnect.Core.Logging;
using AmazonDirectConnect.Core.Models;

namespace AmazonDirectConnect;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Direct Connect. 63 operation(s).
/// </summary>
public sealed class AmazonDirectConnectClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDirectConnectClient(HttpClient httpClient, AmazonDirectConnectClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDirectConnectClient/2012-10-25 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2012-10-25"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DIRECT_CONNECT_LOG"),
            "AmazonDirectConnectClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AwsDirectConnect AwsDirectConnect => field ??= new AwsDirectConnect(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ResiliencyGroupApi ResiliencyGroupApi => field ??= new ResiliencyGroupApi(_rawClient, _server, _auth);
}
