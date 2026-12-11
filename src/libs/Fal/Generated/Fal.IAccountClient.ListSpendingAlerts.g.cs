#nullable enable

namespace Fal
{
    public partial interface IAccountClient
    {
        /// <summary>
        /// List Spending Alerts<br/>
        /// Returns the spending alerts on your account, newest first.<br/>
        /// An alert watches spend in a daily, weekly or monthly window for the whole team, one API key, or one member, and fires once the threshold is reached. With `auto_lock` it also places a spending lock on the subject.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:read`. Key presets that include them: `BILLING`, `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="limit">
        /// Maximum number of items to return. Actual maximum depends on query type and expansion parameters.<br/>
        /// Example: 50
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from previous response. Encodes the page number.<br/>
        /// Example: Mg==
        /// </param>
        /// <param name="subjectType">
        /// Only return controls on this kind of subject<br/>
        /// Example: api_key
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.ListSpendingAlertsResponse> ListSpendingAlertsAsync(
            int? limit = default,
            string? cursor = default,
            global::Fal.ListSpendingAlertsSubjectType? subjectType = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Spending Alerts<br/>
        /// Returns the spending alerts on your account, newest first.<br/>
        /// An alert watches spend in a daily, weekly or monthly window for the whole team, one API key, or one member, and fires once the threshold is reached. With `auto_lock` it also places a spending lock on the subject.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:read`. Key presets that include them: `BILLING`, `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="limit">
        /// Maximum number of items to return. Actual maximum depends on query type and expansion parameters.<br/>
        /// Example: 50
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from previous response. Encodes the page number.<br/>
        /// Example: Mg==
        /// </param>
        /// <param name="subjectType">
        /// Only return controls on this kind of subject<br/>
        /// Example: api_key
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.ListSpendingAlertsResponse>> ListSpendingAlertsAsResponseAsync(
            int? limit = default,
            string? cursor = default,
            global::Fal.ListSpendingAlertsSubjectType? subjectType = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}