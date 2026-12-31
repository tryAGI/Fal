#nullable enable

namespace Fal
{
    public partial interface IServerlessClient
    {
        /// <summary>
        /// List Runners<br/>
        /// Lists individual runners for the authenticated account. By default, only current runners are returned.<br/>
        /// To include historical runners, provide both `start` and `end` with time zones.<br/>
        /// The window can span up to 90 days and must start within the last 90 days.<br/>
        /// To fetch the next page, pass `next_cursor` as `cursor` with the same filters.<br/>
        /// **Required permissions:** `serverless:runners:read`. Key presets that include them: `SERVERLESS`, `COMPUTE`, `READONLY`, `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="application">
        /// Application name<br/>
        /// Example: my-app
        /// </param>
        /// <param name="revisionId">
        /// Application revision ID<br/>
        /// Example: 4db8c994-be37-4564-b006-50fd4e26db75
        /// </param>
        /// <param name="state">
        /// Repeat to match any listed state, e.g. state=RUNNING&amp;state=IDLE. Known states include PENDING, CRASH_BACKOFF, SETUP, DOCKER_PULL, IDLE, RUNNING, DRAINING, TERMINATING, TERMINATED and FAILED.<br/>
        /// Example: [RUNNING, IDLE]
        /// </param>
        /// <param name="runSource">
        /// Source that started the runner. Known sources include grpc-run, grpc-register, grpc-build-environment, gateway and cron.<br/>
        /// Example: gateway
        /// </param>
        /// <param name="start">
        /// Inclusive start of the activity window<br/>
        /// Example: 2026-12-10T12:00:00Z
        /// </param>
        /// <param name="end">
        /// Exclusive end of the activity window<br/>
        /// Example: 2026-12-11T12:00:00Z
        /// </param>
        /// <param name="cursor">
        /// Opaque next_cursor from the previous page<br/>
        /// Example: eyJ2IjoxfQ
        /// </param>
        /// <param name="limit">
        /// Maximum number of runners per page<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.ServerlessListRunnersResponse> ServerlessListRunnersAsync(
            string? application = default,
            global::System.Guid? revisionId = default,
            global::System.Collections.Generic.IList<string>? state = default,
            string? runSource = default,
            global::System.DateTime? start = default,
            global::System.DateTime? end = default,
            string? cursor = default,
            int? limit = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Runners<br/>
        /// Lists individual runners for the authenticated account. By default, only current runners are returned.<br/>
        /// To include historical runners, provide both `start` and `end` with time zones.<br/>
        /// The window can span up to 90 days and must start within the last 90 days.<br/>
        /// To fetch the next page, pass `next_cursor` as `cursor` with the same filters.<br/>
        /// **Required permissions:** `serverless:runners:read`. Key presets that include them: `SERVERLESS`, `COMPUTE`, `READONLY`, `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="application">
        /// Application name<br/>
        /// Example: my-app
        /// </param>
        /// <param name="revisionId">
        /// Application revision ID<br/>
        /// Example: 4db8c994-be37-4564-b006-50fd4e26db75
        /// </param>
        /// <param name="state">
        /// Repeat to match any listed state, e.g. state=RUNNING&amp;state=IDLE. Known states include PENDING, CRASH_BACKOFF, SETUP, DOCKER_PULL, IDLE, RUNNING, DRAINING, TERMINATING, TERMINATED and FAILED.<br/>
        /// Example: [RUNNING, IDLE]
        /// </param>
        /// <param name="runSource">
        /// Source that started the runner. Known sources include grpc-run, grpc-register, grpc-build-environment, gateway and cron.<br/>
        /// Example: gateway
        /// </param>
        /// <param name="start">
        /// Inclusive start of the activity window<br/>
        /// Example: 2026-12-10T12:00:00Z
        /// </param>
        /// <param name="end">
        /// Exclusive end of the activity window<br/>
        /// Example: 2026-12-11T12:00:00Z
        /// </param>
        /// <param name="cursor">
        /// Opaque next_cursor from the previous page<br/>
        /// Example: eyJ2IjoxfQ
        /// </param>
        /// <param name="limit">
        /// Maximum number of runners per page<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.ServerlessListRunnersResponse>> ServerlessListRunnersAsResponseAsync(
            string? application = default,
            global::System.Guid? revisionId = default,
            global::System.Collections.Generic.IList<string>? state = default,
            string? runSource = default,
            global::System.DateTime? start = default,
            global::System.DateTime? end = default,
            string? cursor = default,
            int? limit = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}