#nullable enable

namespace Fal
{
    public partial interface IAccountClient
    {
        /// <summary>
        /// List Spending Locks<br/>
        /// Returns the spending locks on your account, newest first, including lifted ones unless you filter with `is_active`.<br/>
        /// While a lock is active, model requests made by its subject are refused: every request on the team for `team`, requests with that key for `api_key`, and that member's signed-in requests for `member`.<br/>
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
        /// <param name="isActive">
        /// Only return locks that block spend now (`true`), or ones that don't (`false`): lifted, expired, or not yet started<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.ListSpendingLocksResponse> ListSpendingLocksAsync(
            int? limit = default,
            string? cursor = default,
            global::Fal.ListSpendingLocksSubjectType? subjectType = default,
            global::Fal.ListSpendingLocksIsActive? isActive = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Spending Locks<br/>
        /// Returns the spending locks on your account, newest first, including lifted ones unless you filter with `is_active`.<br/>
        /// While a lock is active, model requests made by its subject are refused: every request on the team for `team`, requests with that key for `api_key`, and that member's signed-in requests for `member`.<br/>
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
        /// <param name="isActive">
        /// Only return locks that block spend now (`true`), or ones that don't (`false`): lifted, expired, or not yet started<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.ListSpendingLocksResponse>> ListSpendingLocksAsResponseAsync(
            int? limit = default,
            string? cursor = default,
            global::Fal.ListSpendingLocksSubjectType? subjectType = default,
            global::Fal.ListSpendingLocksIsActive? isActive = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}