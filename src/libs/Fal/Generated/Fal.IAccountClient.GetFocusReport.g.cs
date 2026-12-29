#nullable enable

namespace Fal
{
    public partial interface IAccountClient
    {
        /// <summary>
        /// FOCUS Report<br/>
        /// Returns a FOCUS compliant billing report as a CSV download.<br/>
        /// &gt; **Availability:** This endpoint is available to enterprise customers with FOCUS reports enabled. Contact your account team or support@fal.ai to request access.<br/>
        /// Supports three data sources:<br/>
        /// - **invoice**: Finalized invoice data for a billing month. Includes usage charges, credits, and taxes.<br/>
        /// - **estimate**: Real-time usage estimates for a date range. Pre-invoice data that may change once invoiced.<br/>
        /// - **tagged-estimate**: Those same estimates with the `Tags` column populated from the `X-Fal-Tags` tags set on your requests. Requires tagged reporting to be enabled for the account; recent usage is delayed relative to `estimate`.<br/>
        /// The report follows the [FinOps FOCUS specification](https://focus.finops.org/) for cloud billing data interoperability.<br/>
        /// **Invoice reports** default to the most recently available billing month.<br/>
        /// **Usage estimates** default to the last 24 hours, with a maximum 90-day date range.<br/>
        /// With `bound_to_timeframe=true`, an edge is left unaligned (a partial first or last bucket) when aligning it would reach before the earliest available estimate data or exceed the 90-day range.<br/>
        /// **Organization roots** may pass `expand=organization` to report the whole<br/>
        /// organization — each team as a `BillingAccount`, plus per-team `SubAccount`<br/>
        /// attribution under shared (pooled) billing. Without it, the report is<br/>
        /// single-account, and the estimate covers only the calling account. Note: under<br/>
        /// pooled billing the **invoice** source already spans all pooled teams even<br/>
        /// without `expand` (they share one billing customer); `expand=organization` adds the<br/>
        /// per-team `SubAccount` breakdown.<br/>
        ///     <br/>
        /// **Required permissions:** `billing:usage:read`, `auth:keys:read`, `account:users:read`. Key presets that include them: `BILLING`, `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="source">
        /// Report source. 'invoice' returns finalized invoice data for a billing month. 'estimate' returns real-time usage estimates for a date range. 'tagged-estimate' returns those same estimates with the Tags column populated from the X-Fal-Tags tags set on your requests; it requires tagged reporting to be enabled for the account, and recent usage is delayed relative to 'estimate'.<br/>
        /// Example: invoice
        /// </param>
        /// <param name="billingMonth">
        /// Billing month (YYYY-MM) — selects invoices by their issue date (when the invoice was issued). Used with source=invoice. Defaults to the current billing month.<br/>
        /// Example: 2025-02
        /// </param>
        /// <param name="chargeMonth">
        /// Charge month (YYYY-MM) — selects line items by the period charges were incurred, capturing them even when split across invoices issued in different months. Alternative to billing_month. Used with source=invoice.<br/>
        /// Example: 2025-01
        /// </param>
        /// <param name="expand">
        /// Expand the report to the whole organization. Only valid for an organization root; each team is reported as a BillingAccount and, under shared (pooled) billing, per-team SubAccount attribution is added. Omit for a single-account report.<br/>
        /// Example: organization
        /// </param>
        /// <param name="start">
        /// Start date in ISO8601 format (e.g., '2025-01-01T00:00:00Z' or '2025-01-01'). Defaults to 24 hours ago.<br/>
        /// Example: 2025-01-01T00:00:00Z
        /// </param>
        /// <param name="end">
        /// End date in ISO8601 format, exclusive (e.g., '2025-02-01T00:00:00Z' or '2025-02-01'). Data up to but not including this timestamp is returned. Defaults to current time.<br/>
        /// Example: 2025-02-01T00:00:00Z
        /// </param>
        /// <param name="timezone">
        /// Timezone for date aggregation and boundaries. All timestamps in responses are in UTC, but this controls how dates are bucketed.<br/>
        /// Default Value: UTC<br/>
        /// Example: UTC
        /// </param>
        /// <param name="timeframe">
        /// Aggregation timeframe for timeseries data (auto-detected from date range if not specified). Auto-detection uses: minute (&lt;2h), hour (&lt;2d), day (&lt;64d), week (&lt;183d), month (&gt;=183d).<br/>
        /// Example: day
        /// </param>
        /// <param name="boundToTimeframe">
        /// Whether to adjust start/end dates to align with timeframe boundaries and use exclusive end. Defaults to true. When true, dates are aligned to the start of the timeframe period (e.g., start of day) and end is made exclusive (e.g., start of next day). When false, uses exact dates provided.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetFocusReportAsync(
            global::Fal.GetFocusReportSource source,
            string? billingMonth = default,
            string? chargeMonth = default,
            global::Fal.GetFocusReportExpand? expand = default,
            global::Fal.AnyOf<global::System.DateTime?, string>? start = default,
            global::Fal.AnyOf<global::System.DateTime?, string>? end = default,
            string? timezone = default,
            global::Fal.GetFocusReportTimeframe? timeframe = default,
            global::Fal.GetFocusReportBoundToTimeframe? boundToTimeframe = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// FOCUS Report<br/>
        /// Returns a FOCUS compliant billing report as a CSV download.<br/>
        /// &gt; **Availability:** This endpoint is available to enterprise customers with FOCUS reports enabled. Contact your account team or support@fal.ai to request access.<br/>
        /// Supports three data sources:<br/>
        /// - **invoice**: Finalized invoice data for a billing month. Includes usage charges, credits, and taxes.<br/>
        /// - **estimate**: Real-time usage estimates for a date range. Pre-invoice data that may change once invoiced.<br/>
        /// - **tagged-estimate**: Those same estimates with the `Tags` column populated from the `X-Fal-Tags` tags set on your requests. Requires tagged reporting to be enabled for the account; recent usage is delayed relative to `estimate`.<br/>
        /// The report follows the [FinOps FOCUS specification](https://focus.finops.org/) for cloud billing data interoperability.<br/>
        /// **Invoice reports** default to the most recently available billing month.<br/>
        /// **Usage estimates** default to the last 24 hours, with a maximum 90-day date range.<br/>
        /// With `bound_to_timeframe=true`, an edge is left unaligned (a partial first or last bucket) when aligning it would reach before the earliest available estimate data or exceed the 90-day range.<br/>
        /// **Organization roots** may pass `expand=organization` to report the whole<br/>
        /// organization — each team as a `BillingAccount`, plus per-team `SubAccount`<br/>
        /// attribution under shared (pooled) billing. Without it, the report is<br/>
        /// single-account, and the estimate covers only the calling account. Note: under<br/>
        /// pooled billing the **invoice** source already spans all pooled teams even<br/>
        /// without `expand` (they share one billing customer); `expand=organization` adds the<br/>
        /// per-team `SubAccount` breakdown.<br/>
        ///     <br/>
        /// **Required permissions:** `billing:usage:read`, `auth:keys:read`, `account:users:read`. Key presets that include them: `BILLING`, `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="source">
        /// Report source. 'invoice' returns finalized invoice data for a billing month. 'estimate' returns real-time usage estimates for a date range. 'tagged-estimate' returns those same estimates with the Tags column populated from the X-Fal-Tags tags set on your requests; it requires tagged reporting to be enabled for the account, and recent usage is delayed relative to 'estimate'.<br/>
        /// Example: invoice
        /// </param>
        /// <param name="billingMonth">
        /// Billing month (YYYY-MM) — selects invoices by their issue date (when the invoice was issued). Used with source=invoice. Defaults to the current billing month.<br/>
        /// Example: 2025-02
        /// </param>
        /// <param name="chargeMonth">
        /// Charge month (YYYY-MM) — selects line items by the period charges were incurred, capturing them even when split across invoices issued in different months. Alternative to billing_month. Used with source=invoice.<br/>
        /// Example: 2025-01
        /// </param>
        /// <param name="expand">
        /// Expand the report to the whole organization. Only valid for an organization root; each team is reported as a BillingAccount and, under shared (pooled) billing, per-team SubAccount attribution is added. Omit for a single-account report.<br/>
        /// Example: organization
        /// </param>
        /// <param name="start">
        /// Start date in ISO8601 format (e.g., '2025-01-01T00:00:00Z' or '2025-01-01'). Defaults to 24 hours ago.<br/>
        /// Example: 2025-01-01T00:00:00Z
        /// </param>
        /// <param name="end">
        /// End date in ISO8601 format, exclusive (e.g., '2025-02-01T00:00:00Z' or '2025-02-01'). Data up to but not including this timestamp is returned. Defaults to current time.<br/>
        /// Example: 2025-02-01T00:00:00Z
        /// </param>
        /// <param name="timezone">
        /// Timezone for date aggregation and boundaries. All timestamps in responses are in UTC, but this controls how dates are bucketed.<br/>
        /// Default Value: UTC<br/>
        /// Example: UTC
        /// </param>
        /// <param name="timeframe">
        /// Aggregation timeframe for timeseries data (auto-detected from date range if not specified). Auto-detection uses: minute (&lt;2h), hour (&lt;2d), day (&lt;64d), week (&lt;183d), month (&gt;=183d).<br/>
        /// Example: day
        /// </param>
        /// <param name="boundToTimeframe">
        /// Whether to adjust start/end dates to align with timeframe boundaries and use exclusive end. Defaults to true. When true, dates are aligned to the start of the timeframe period (e.g., start of day) and end is made exclusive (e.g., start of next day). When false, uses exact dates provided.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<string>> GetFocusReportAsResponseAsync(
            global::Fal.GetFocusReportSource source,
            string? billingMonth = default,
            string? chargeMonth = default,
            global::Fal.GetFocusReportExpand? expand = default,
            global::Fal.AnyOf<global::System.DateTime?, string>? start = default,
            global::Fal.AnyOf<global::System.DateTime?, string>? end = default,
            string? timezone = default,
            global::Fal.GetFocusReportTimeframe? timeframe = default,
            global::Fal.GetFocusReportBoundToTimeframe? boundToTimeframe = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}