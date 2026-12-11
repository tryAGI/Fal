#nullable enable

namespace Fal
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// Delete Organization Spending Lock<br/>
        /// Deletes a spending lock on a team, which lifts it and removes it from the record. To unlock but keep the record, update it with `is_active: false` instead.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team. A lock on the root team does not cover the other teams.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="lockId">
        /// ID of the spending lock<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="teamUsername">
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="idempotencyKey">
        /// Optional idempotency key for safe request retries<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteOrganizationSpendingLockAsync(
            global::System.Guid lockId,
            string teamUsername,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Organization Spending Lock<br/>
        /// Deletes a spending lock on a team, which lifts it and removes it from the record. To unlock but keep the record, update it with `is_active: false` instead.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team. A lock on the root team does not cover the other teams.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="lockId">
        /// ID of the spending lock<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="teamUsername">
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="idempotencyKey">
        /// Optional idempotency key for safe request retries<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse> DeleteOrganizationSpendingLockAsResponseAsync(
            global::System.Guid lockId,
            string teamUsername,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}