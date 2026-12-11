#nullable enable

namespace Fal
{
    public partial interface IAccountClient
    {
        /// <summary>
        /// Update Spending Lock<br/>
        /// Unlocks a spending lock (`is_active: false`), or changes when it ends or its reason. Omitted fields are kept. The lifted lock stays in the list for the record.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="lockId">
        /// ID of the spending lock<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.UpdateSpendingLockResponse> UpdateSpendingLockAsync(
            global::System.Guid lockId,

            global::Fal.UpdateSpendingLockRequest request,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Spending Lock<br/>
        /// Unlocks a spending lock (`is_active: false`), or changes when it ends or its reason. Omitted fields are kept. The lifted lock stays in the list for the record.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="lockId">
        /// ID of the spending lock<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.UpdateSpendingLockResponse>> UpdateSpendingLockAsResponseAsync(
            global::System.Guid lockId,

            global::Fal.UpdateSpendingLockRequest request,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Spending Lock<br/>
        /// Unlocks a spending lock (`is_active: false`), or changes when it ends or its reason. Omitted fields are kept. The lifted lock stays in the list for the record.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="lockId">
        /// ID of the spending lock<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="isActive">
        /// Set to false to lift the lock for good. A lock past its ends_at already reads false; to extend it, send ends_at alone.<br/>
        /// Example: false
        /// </param>
        /// <param name="endsAt">
        /// ISO8601 timestamp when the lock lifts by itself. Send null to keep it until unlocked.<br/>
        /// Example: 2026-12-01T00:00:00Z
        /// </param>
        /// <param name="reason">
        /// Why the lock is placed. Defaults to `spending_limit`.<br/>
        /// Example: Monthly budget reached
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.UpdateSpendingLockResponse> UpdateSpendingLockAsync(
            global::System.Guid lockId,
            bool? isActive = default,
            global::System.DateTime? endsAt = default,
            string? reason = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}