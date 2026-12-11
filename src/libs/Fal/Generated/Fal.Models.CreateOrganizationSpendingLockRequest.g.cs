
#nullable enable

namespace Fal
{
    /// <summary>
    /// A spending lock to place on a team in the organization
    /// </summary>
    public sealed partial class CreateOrganizationSpendingLockRequest
    {
        /// <summary>
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </summary>
        /// <example>acme-ml-team</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_username")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamUsername { get; set; }

        /// <summary>
        /// What the control applies to: `team` covers all spend on the team, `api_key` one API key. Controls on a member are made in the dashboard.<br/>
        /// Example: api_key
        /// </summary>
        /// <example>api_key</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Fal.JsonConverters.CreateOrganizationSpendingLockRequestSubjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Fal.CreateOrganizationSpendingLockRequestSubjectType SubjectType { get; set; }

        /// <summary>
        /// The key ID for an `api_key` subject. Omit it for `team`: the control covers the team it is created on.<br/>
        /// Example: a1b2c3d4e5f6
        /// </summary>
        /// <example>a1b2c3d4e5f6</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_id")]
        public string? SubjectId { get; set; }

        /// <summary>
        /// Why the lock is placed. Defaults to `spending_limit`.<br/>
        /// Example: Monthly budget reached
        /// </summary>
        /// <example>Monthly budget reached</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the lock lifts by itself. Omit to keep it until unlocked.<br/>
        /// Example: 2026-12-01T00:00:00Z
        /// </summary>
        /// <example>2026-12-01T00:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ends_at")]
        public global::System.DateTime? EndsAt { get; set; }

        /// <summary>
        /// Free-form data to store with the lock, up to 4 KiB<br/>
        /// Example: {"ticket":"OPS-1234"}
        /// </summary>
        /// <example>{"ticket":"OPS-1234"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrganizationSpendingLockRequest" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOrganizationSpendingLockRequest(
            string teamUsername,
            global::Fal.CreateOrganizationSpendingLockRequestSubjectType subjectType,
            string? subjectId,
            string? reason,
            global::System.DateTime? endsAt,
            object? metadata)
        {
            this.TeamUsername = teamUsername ?? throw new global::System.ArgumentNullException(nameof(teamUsername));
            this.SubjectType = subjectType;
            this.SubjectId = subjectId;
            this.Reason = reason;
            this.EndsAt = endsAt;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrganizationSpendingLockRequest" /> class.
        /// </summary>
        public CreateOrganizationSpendingLockRequest()
        {
        }

    }
}