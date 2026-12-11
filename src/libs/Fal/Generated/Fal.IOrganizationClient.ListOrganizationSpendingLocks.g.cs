#nullable enable

namespace Fal
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// List Organization Spending Locks<br/>
        /// Returns the spending locks on the organization and its teams, newest first, including lifted ones unless you filter with `is_active`. Filter to one team with `team_username`.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team. A lock on the root team does not cover the other teams.<br/>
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
        /// <param name="teamUsername">
        /// Only return controls on this team<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.ListOrganizationSpendingLocksResponse> ListOrganizationSpendingLocksAsync(
            int? limit = default,
            string? cursor = default,
            global::Fal.ListOrganizationSpendingLocksSubjectType? subjectType = default,
            global::Fal.ListOrganizationSpendingLocksIsActive? isActive = default,
            string? teamUsername = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Organization Spending Locks<br/>
        /// Returns the spending locks on the organization and its teams, newest first, including lifted ones unless you filter with `is_active`. Filter to one team with `team_username`.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team. A lock on the root team does not cover the other teams.<br/>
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
        /// <param name="teamUsername">
        /// Only return controls on this team<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.ListOrganizationSpendingLocksResponse>> ListOrganizationSpendingLocksAsResponseAsync(
            int? limit = default,
            string? cursor = default,
            global::Fal.ListOrganizationSpendingLocksSubjectType? subjectType = default,
            global::Fal.ListOrganizationSpendingLocksIsActive? isActive = default,
            string? teamUsername = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}