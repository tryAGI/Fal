
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Fal
{
    public partial class ModelsClient
    {


        private static readonly global::Fal.EndPointSecurityRequirement s_EstimatePricingSecurityRequirement0 =
            new global::Fal.EndPointSecurityRequirement
            {
                Authorizations = new global::Fal.EndPointAuthorizationRequirement[]
                {                    new global::Fal.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Fal.EndPointSecurityRequirement[] s_EstimatePricingSecurityRequirements =
            new global::Fal.EndPointSecurityRequirement[]
            {                s_EstimatePricingSecurityRequirement0,
            };
        partial void PrepareEstimatePricingArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand,
            global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3> request);
        partial void PrepareEstimatePricingRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand,
            global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3> request);
        partial void ProcessEstimatePricingResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessEstimatePricingResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Estimate cost<br/>
        /// Estimates what requests would cost before you run them.<br/>
        /// **Request-based estimates** (`items`): send each request's endpoint and<br/>
        /// input, and get back what it would cost if it succeeds. Each endpoint's own<br/>
        /// estimate reads the input to predict what the request uses (images, seconds,<br/>
        /// characters, ...), and the endpoint's current price list prices it. Only<br/>
        /// account pricing (below) matches what your account is billed, and even then an<br/>
        /// estimate can differ slightly from the billed amount.<br/>
        /// Amounts are decimal strings in USD. `cost_subtotal` is the list price<br/>
        /// before any discount; `cost_total` is the price after the discount the<br/>
        /// response's `pricing` gives, and `cost_discount` is the difference. An<br/>
        /// estimate is advisory, not a price lock, and estimating is never billed.<br/>
        /// **Public or account pricing:** by default `cost_total` uses public prices<br/>
        /// (`pricing: "public"`): list price, or a promotion every account gets. Pass<br/>
        /// `expand=account_pricing` to price it at your account's own prices and<br/>
        /// discounts (`pricing: "account"`): custom prices, subscription and plan<br/>
        /// discounts. Any key that can call this API can ask for its own account's<br/>
        /// prices. `expand` applies only to `items`. When a discount can't be worked out, the<br/>
        /// item's `cost_total` is null with a `discount_unavailable` warning, and<br/>
        /// `cost_subtotal` still holds the list price.<br/>
        /// - Up to 20 items per call, one request each<br/>
        /// - Items are priced on their own: one that can't be priced reports why in its<br/>
        ///   `error` and never fails the others<br/>
        /// - `status` is `partial` when a quantity can't be predicted from the input<br/>
        ///   (`quantity_unavailable` in `warnings`); `cost_subtotal` then sums only what can<br/>
        /// - Endpoints without request-based pricing yet return `not_supported`<br/>
        /// **Deprecated:** `estimate_type` with `historical_api_price` (calls ×<br/>
        /// historical cost per call) or `unit_price` (units × one unit price). They keep<br/>
        /// working for now; use `items` instead.<br/>
        /// **Authentication:** Required. Users must provide a valid API key.<br/>
        /// See [fal.ai pricing](https://fal.ai/pricing) for more details.<br/>
        ///     <br/>
        /// **Required permissions:** none. Any authenticated caller can use this API.
        /// </summary>
        /// <param name="expand">
        /// account_pricing: price cost_total at your account's own prices and discounts (custom prices, subscription and plan discounts) instead of public prices.<br/>
        /// Example: account_pricing
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>> EstimatePricingAsync(

            global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3> request,
            global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await EstimatePricingAsResponseAsync(

                request: request,
                expand: expand,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Estimate cost<br/>
        /// Estimates what requests would cost before you run them.<br/>
        /// **Request-based estimates** (`items`): send each request's endpoint and<br/>
        /// input, and get back what it would cost if it succeeds. Each endpoint's own<br/>
        /// estimate reads the input to predict what the request uses (images, seconds,<br/>
        /// characters, ...), and the endpoint's current price list prices it. Only<br/>
        /// account pricing (below) matches what your account is billed, and even then an<br/>
        /// estimate can differ slightly from the billed amount.<br/>
        /// Amounts are decimal strings in USD. `cost_subtotal` is the list price<br/>
        /// before any discount; `cost_total` is the price after the discount the<br/>
        /// response's `pricing` gives, and `cost_discount` is the difference. An<br/>
        /// estimate is advisory, not a price lock, and estimating is never billed.<br/>
        /// **Public or account pricing:** by default `cost_total` uses public prices<br/>
        /// (`pricing: "public"`): list price, or a promotion every account gets. Pass<br/>
        /// `expand=account_pricing` to price it at your account's own prices and<br/>
        /// discounts (`pricing: "account"`): custom prices, subscription and plan<br/>
        /// discounts. Any key that can call this API can ask for its own account's<br/>
        /// prices. `expand` applies only to `items`. When a discount can't be worked out, the<br/>
        /// item's `cost_total` is null with a `discount_unavailable` warning, and<br/>
        /// `cost_subtotal` still holds the list price.<br/>
        /// - Up to 20 items per call, one request each<br/>
        /// - Items are priced on their own: one that can't be priced reports why in its<br/>
        ///   `error` and never fails the others<br/>
        /// - `status` is `partial` when a quantity can't be predicted from the input<br/>
        ///   (`quantity_unavailable` in `warnings`); `cost_subtotal` then sums only what can<br/>
        /// - Endpoints without request-based pricing yet return `not_supported`<br/>
        /// **Deprecated:** `estimate_type` with `historical_api_price` (calls ×<br/>
        /// historical cost per call) or `unit_price` (units × one unit price). They keep<br/>
        /// working for now; use `items` instead.<br/>
        /// **Authentication:** Required. Users must provide a valid API key.<br/>
        /// See [fal.ai pricing](https://fal.ai/pricing) for more details.<br/>
        ///     <br/>
        /// **Required permissions:** none. Any authenticated caller can use this API.
        /// </summary>
        /// <param name="expand">
        /// account_pricing: price cost_total at your account's own prices and discounts (custom prices, subscription and plan discounts) instead of public prices.<br/>
        /// Example: account_pricing
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>>> EstimatePricingAsResponseAsync(

            global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3> request,
            global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareEstimatePricingArguments(
                httpClient: HttpClient,
                expand: ref expand,
                request: request);


            var __authorizations = global::Fal.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_EstimatePricingSecurityRequirements,
                operationName: "EstimatePricingAsync");

            using var __timeoutCancellationTokenSource = global::Fal.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Fal.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Fal.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Fal.PathBuilder(
                                path: "/models/pricing/estimate",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("expand", expand?.Match(
                static x => (global::System.Collections.Generic.IEnumerable<string?>)new string?[] { x },
                static x => (global::System.Collections.Generic.IEnumerable<string?>)global::System.Linq.Enumerable.Select(x, static item => item),
                validate: false), delimiter: ",", explode: true)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Fal.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Fal.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareEstimatePricingRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    expand: expand,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Fal.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Fal.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "EstimatePricing",
                                methodName: "EstimatePricingAsync",
                                pathTemplate: "\"/models/pricing/estimate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Fal.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Fal.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Fal.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Fal.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "EstimatePricing",
                                methodName: "EstimatePricingAsync",
                                pathTemplate: "\"/models/pricing/estimate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Fal.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Fal.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Fal.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Fal.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Fal.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Fal.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "EstimatePricing",
                                methodName: "EstimatePricingAsync",
                                pathTemplate: "\"/models/pricing/estimate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Fal.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessEstimatePricingResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Fal.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Fal.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "EstimatePricing",
                                methodName: "EstimatePricingAsync",
                                pathTemplate: "\"/models/pricing/estimate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Fal.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Fal.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "EstimatePricing",
                                methodName: "EstimatePricingAsync",
                                pathTemplate: "\"/models/pricing/estimate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Invalid request parameters
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::Fal.EstimatePricingResponse2? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse2.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse2.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::Fal.ApiException<global::Fal.EstimatePricingResponse2>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Authentication required
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::Fal.EstimatePricingResponse3? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse3.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse3.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::Fal.ApiException<global::Fal.EstimatePricingResponse3>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Access denied
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::Fal.EstimatePricingResponse4? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse4.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse4.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::Fal.ApiException<global::Fal.EstimatePricingResponse4>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Resource not found
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                global::Fal.EstimatePricingResponse5? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse5.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse5.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::Fal.ApiException<global::Fal.EstimatePricingResponse5>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 is { Length: > 0 } ? __content_404 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseObject: __value_404,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Rate limit exceeded
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::Fal.EstimatePricingResponse6? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse6.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse6.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::Fal.ApiException<global::Fal.EstimatePricingResponse6>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Prices are temporarily unavailable. Try again later.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::Fal.EstimatePricingResponse7? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse7.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::Fal.EstimatePricingResponse7.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::Fal.ApiException<global::Fal.EstimatePricingResponse7>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessEstimatePricingResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Fal.AutoSDKHttpResponse<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Fal.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Fal.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Fal.AutoSDKHttpResponse<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Fal.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Fal.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Estimate cost<br/>
        /// Estimates what requests would cost before you run them.<br/>
        /// **Request-based estimates** (`items`): send each request's endpoint and<br/>
        /// input, and get back what it would cost if it succeeds. Each endpoint's own<br/>
        /// estimate reads the input to predict what the request uses (images, seconds,<br/>
        /// characters, ...), and the endpoint's current price list prices it. Only<br/>
        /// account pricing (below) matches what your account is billed, and even then an<br/>
        /// estimate can differ slightly from the billed amount.<br/>
        /// Amounts are decimal strings in USD. `cost_subtotal` is the list price<br/>
        /// before any discount; `cost_total` is the price after the discount the<br/>
        /// response's `pricing` gives, and `cost_discount` is the difference. An<br/>
        /// estimate is advisory, not a price lock, and estimating is never billed.<br/>
        /// **Public or account pricing:** by default `cost_total` uses public prices<br/>
        /// (`pricing: "public"`): list price, or a promotion every account gets. Pass<br/>
        /// `expand=account_pricing` to price it at your account's own prices and<br/>
        /// discounts (`pricing: "account"`): custom prices, subscription and plan<br/>
        /// discounts. Any key that can call this API can ask for its own account's<br/>
        /// prices. `expand` applies only to `items`. When a discount can't be worked out, the<br/>
        /// item's `cost_total` is null with a `discount_unavailable` warning, and<br/>
        /// `cost_subtotal` still holds the list price.<br/>
        /// - Up to 20 items per call, one request each<br/>
        /// - Items are priced on their own: one that can't be priced reports why in its<br/>
        ///   `error` and never fails the others<br/>
        /// - `status` is `partial` when a quantity can't be predicted from the input<br/>
        ///   (`quantity_unavailable` in `warnings`); `cost_subtotal` then sums only what can<br/>
        /// - Endpoints without request-based pricing yet return `not_supported`<br/>
        /// **Deprecated:** `estimate_type` with `historical_api_price` (calls ×<br/>
        /// historical cost per call) or `unit_price` (units × one unit price). They keep<br/>
        /// working for now; use `items` instead.<br/>
        /// **Authentication:** Required. Users must provide a valid API key.<br/>
        /// See [fal.ai pricing](https://fal.ai/pricing) for more details.<br/>
        ///     <br/>
        /// **Required permissions:** none. Any authenticated caller can use this API.
        /// </summary>
        /// <param name="expand">
        /// account_pricing: price cost_total at your account's own prices and discounts (custom prices, subscription and plan discounts) instead of public prices.<br/>
        /// Example: account_pricing
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>> EstimatePricingAsync(
            global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3>
            {
            };

            return await EstimatePricingAsync(
                expand: expand,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}