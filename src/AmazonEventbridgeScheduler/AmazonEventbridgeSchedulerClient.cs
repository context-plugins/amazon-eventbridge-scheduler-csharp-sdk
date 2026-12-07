using System.Net.Http;
using AmazonEventbridgeScheduler.Api;
using AmazonEventbridgeScheduler.Core;
using AmazonEventbridgeScheduler.Core.Configuration;
using AmazonEventbridgeScheduler.Core.Logging;
using AmazonEventbridgeScheduler.Core.Models;

namespace AmazonEventbridgeScheduler;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon EventBridge Scheduler. 4 operation(s).
/// </summary>
public sealed class AmazonEventbridgeSchedulerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEventbridgeSchedulerClient(HttpClient httpClient, AmazonEventbridgeSchedulerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEventbridgeSchedulerClient/2021-06-30 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2021-06-30"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_EVENTBRIDGE_SCHEDULER_LOG"),
            "AmazonEventbridgeSchedulerClient",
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

    public ScheduleGroups ScheduleGroups => field ??= new ScheduleGroups(_rawClient, _server, _auth);

    public Schedules Schedules => field ??= new Schedules(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
