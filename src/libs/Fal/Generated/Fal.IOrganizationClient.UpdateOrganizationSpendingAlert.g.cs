#nullable enable

namespace Fal
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// Update Organization Spending Alert<br/>
        /// Changes the threshold of a spending alert on a team, turns it on or off, or turns `auto_lock` on or off. Omitted fields are kept.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="alertId">
        /// ID of the spending alert<br/>
        /// Example: 0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f
        /// </param>
        /// <param name="teamUsername">
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.UpdateOrganizationSpendingAlertResponse> UpdateOrganizationSpendingAlertAsync(
            global::System.Guid alertId,
            string teamUsername,

            global::Fal.UpdateOrganizationSpendingAlertRequest request,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organization Spending Alert<br/>
        /// Changes the threshold of a spending alert on a team, turns it on or off, or turns `auto_lock` on or off. Omitted fields are kept.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="alertId">
        /// ID of the spending alert<br/>
        /// Example: 0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f
        /// </param>
        /// <param name="teamUsername">
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.UpdateOrganizationSpendingAlertResponse>> UpdateOrganizationSpendingAlertAsResponseAsync(
            global::System.Guid alertId,
            string teamUsername,

            global::Fal.UpdateOrganizationSpendingAlertRequest request,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organization Spending Alert<br/>
        /// Changes the threshold of a spending alert on a team, turns it on or off, or turns `auto_lock` on or off. Omitted fields are kept.<br/>
        /// A key can't change or remove a control on itself or on its own team. Use the dashboard, or a key the control doesn't apply to, such as the organization's key for a control on another team.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="alertId">
        /// ID of the spending alert<br/>
        /// Example: 0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f
        /// </param>
        /// <param name="teamUsername">
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="thresholdCents">
        /// Spend in the period, in US cents, that triggers the alert<br/>
        /// Example: 50000
        /// </param>
        /// <param name="isEnabled">
        /// Turn the alert on or off<br/>
        /// Example: false
        /// </param>
        /// <param name="autoLock">
        /// Also place a spending lock on the subject when the threshold is reached. Defaults to false; needs spending locks enabled on the account.<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.UpdateOrganizationSpendingAlertResponse> UpdateOrganizationSpendingAlertAsync(
            global::System.Guid alertId,
            string teamUsername,
            int? thresholdCents = default,
            bool? isEnabled = default,
            bool? autoLock = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}