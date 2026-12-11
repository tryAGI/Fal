#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Fal
{
    public partial interface IModelsClient
    {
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
        /// discounts. That needs an API key with the `billing:usage:read` permission;<br/>
        /// without it the call returns 403. `expand` applies only to `items`. When a discount can't be worked out, the<br/>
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
        /// account_pricing: price cost_total at your account's own prices and discounts (custom prices, subscription and plan discounts) instead of public prices. Needs the billing:usage:read permission.<br/>
        /// Example: account_pricing
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>> EstimatePricingAsync(

            global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3> request,
            global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        /// discounts. That needs an API key with the `billing:usage:read` permission;<br/>
        /// without it the call returns 403. `expand` applies only to `items`. When a discount can't be worked out, the<br/>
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
        /// account_pricing: price cost_total at your account's own prices and discounts (custom prices, subscription and plan discounts) instead of public prices. Needs the billing:usage:read permission.<br/>
        /// Example: account_pricing
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>>> EstimatePricingAsResponseAsync(

            global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3> request,
            global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        /// discounts. That needs an API key with the `billing:usage:read` permission;<br/>
        /// without it the call returns 403. `expand` applies only to `items`. When a discount can't be worked out, the<br/>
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
        /// account_pricing: price cost_total at your account's own prices and discounts (custom prices, subscription and plan discounts) instead of public prices. Needs the billing:usage:read permission.<br/>
        /// Example: account_pricing
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>> EstimatePricingAsync(
            global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? expand = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}