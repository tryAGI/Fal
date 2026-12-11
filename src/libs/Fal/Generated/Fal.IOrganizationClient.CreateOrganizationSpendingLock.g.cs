#nullable enable

namespace Fal
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// Create Organization Spending Lock<br/>
        /// Places a spending lock on a team in the organization. It takes effect immediately. A subject can have one active lock; a second returns 409.<br/>
        /// For a team-wide lock, set `subject_type` to `team` and omit `subject_id`. That also needs `account:users:read`, to look the team up.<br/>
        /// A key that locks itself or its own team can't set `ends_at`; that returns 403. The lock holds until it is lifted from the dashboard or by a key it doesn't apply to.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team. A lock on the root team does not cover the other teams.<br/>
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
        global::System.Threading.Tasks.Task<global::Fal.CreateOrganizationSpendingLockResponse> CreateOrganizationSpendingLockAsync(

            global::Fal.CreateOrganizationSpendingLockRequest request,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Organization Spending Lock<br/>
        /// Places a spending lock on a team in the organization. It takes effect immediately. A subject can have one active lock; a second returns 409.<br/>
        /// For a team-wide lock, set `subject_type` to `team` and omit `subject_id`. That also needs `account:users:read`, to look the team up.<br/>
        /// A key that locks itself or its own team can't set `ends_at`; that returns 403. The lock holds until it is lifted from the dashboard or by a key it doesn't apply to.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team. A lock on the root team does not cover the other teams.<br/>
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
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.CreateOrganizationSpendingLockResponse>> CreateOrganizationSpendingLockAsResponseAsync(

            global::Fal.CreateOrganizationSpendingLockRequest request,
            string? idempotencyKey = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Organization Spending Lock<br/>
        /// Places a spending lock on a team in the organization. It takes effect immediately. A subject can have one active lock; a second returns 409.<br/>
        /// For a team-wide lock, set `subject_type` to `team` and omit `subject_id`. That also needs `account:users:read`, to look the team up.<br/>
        /// A key that locks itself or its own team can't set `ends_at`; that returns 403. The lock holds until it is lifted from the dashboard or by a key it doesn't apply to.<br/>
        /// Must be called with a key on the organization's root team. Name the team with `team_username`; the organization's own username targets its root team. A lock on the root team does not cover the other teams.<br/>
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
        /// <param name="reason">
        /// Why the lock is placed. Defaults to `spending_limit`.<br/>
        /// Example: Monthly budget reached
        /// </param>
        /// <param name="endsAt">
        /// ISO8601 timestamp when the lock lifts by itself. Omit to keep it until unlocked.<br/>
        /// Example: 2026-12-01T00:00:00Z
        /// </param>
        /// <param name="metadata">
        /// Free-form data to store with the lock, up to 4 KiB<br/>
        /// Example: {"ticket":"OPS-1234"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.CreateOrganizationSpendingLockResponse> CreateOrganizationSpendingLockAsync(
            string teamUsername,
            global::Fal.CreateOrganizationSpendingLockRequestSubjectType subjectType,
            string? idempotencyKey = default,
            string? subjectId = default,
            string? reason = default,
            global::System.DateTime? endsAt = default,
            object? metadata = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}