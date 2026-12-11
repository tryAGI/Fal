#nullable enable

namespace Fal
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// Create Organization Spending Alert<br/>
        /// Creates a spending alert on a team in the organization. Each subject can have one alert per period; a second returns 409.<br/>
        /// For a team-wide alert, set `subject_type` to `team` and omit `subject_id`. That also needs `account:users:read`, to look the team up.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key for safe request retries<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.CreateOrganizationSpendingAlertResponse> CreateOrganizationSpendingAlertAsync(

            global::Fal.CreateOrganizationSpendingAlertRequest request,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Organization Spending Alert<br/>
        /// Creates a spending alert on a team in the organization. Each subject can have one alert per period; a second returns 409.<br/>
        /// For a team-wide alert, set `subject_type` to `team` and omit `subject_id`. That also needs `account:users:read`, to look the team up.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key for safe request retries<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.CreateOrganizationSpendingAlertResponse>> CreateOrganizationSpendingAlertAsResponseAsync(

            global::Fal.CreateOrganizationSpendingAlertRequest request,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Organization Spending Alert<br/>
        /// Creates a spending alert on a team in the organization. Each subject can have one alert per period; a second returns 409.<br/>
        /// For a team-wide alert, set `subject_type` to `team` and omit `subject_id`. That also needs `account:users:read`, to look the team up.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team.<br/>
        /// &gt; **Availability:** Spending controls must be enabled on the account. Contact your account team or support@fal.ai to request access. They need an API key with granular permissions: `billing:spending:read` to read, `billing:spending:write` to change. Legacy keys are refused.<br/>
        /// **Required permissions:** `billing:spending:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key for safe request retries<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="teamUsername">
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="subjectType">
        /// What the control applies to: `team` covers all spend on the team, `api_key` one API key. Controls on a member are made in the dashboard.<br/>
        /// Example: api_key
        /// </param>
        /// <param name="subjectId">
        /// The key ID for an `api_key` subject. Omit it for `team`: the control covers the team it is created on.<br/>
        /// Example: a1b2c3d4e5f6
        /// </param>
        /// <param name="period">
        /// Window the threshold applies to, in UTC<br/>
        /// Example: monthly
        /// </param>
        /// <param name="thresholdCents">
        /// Spend in the period, in US cents, that triggers the alert<br/>
        /// Example: 50000
        /// </param>
        /// <param name="autoLock">
        /// Also place a spending lock on the subject when the threshold is reached. Defaults to false; needs spending locks enabled on the account.<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.CreateOrganizationSpendingAlertResponse> CreateOrganizationSpendingAlertAsync(
            string teamUsername,
            global::Fal.CreateOrganizationSpendingAlertRequestSubjectType subjectType,
            global::Fal.CreateOrganizationSpendingAlertRequestPeriod period,
            int thresholdCents,
            string? idempotencyKey = default,
            string? subjectId = default,
            bool? autoLock = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}