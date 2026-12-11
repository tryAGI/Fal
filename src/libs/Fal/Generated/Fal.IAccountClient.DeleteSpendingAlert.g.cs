#nullable enable

namespace Fal
{
    public partial interface IAccountClient
    {
        /// <summary>
        /// Delete Spending Alert<br/>
        /// Deletes a spending alert. A lock it already placed stays until it is lifted.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="alertId">
        /// ID of the spending alert<br/>
        /// Example: 0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f
        /// </param>
        /// <param name="idempotencyKey">
        /// Optional idempotency key for safe request retries<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteSpendingAlertAsync(
            global::System.Guid alertId,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Spending Alert<br/>
        /// Deletes a spending alert. A lock it already placed stays until it is lifted.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="alertId">
        /// ID of the spending alert<br/>
        /// Example: 0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f
        /// </param>
        /// <param name="idempotencyKey">
        /// Optional idempotency key for safe request retries<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse> DeleteSpendingAlertAsResponseAsync(
            global::System.Guid alertId,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}