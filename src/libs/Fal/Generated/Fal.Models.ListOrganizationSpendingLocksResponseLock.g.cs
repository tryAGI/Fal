
#nullable enable

namespace Fal
{
    /// <summary>
    /// A spending lock on a team in the organization
    /// </summary>
    public sealed partial class ListOrganizationSpendingLocksResponseLock
    {
        /// <summary>
        /// Unique identifier for the lock<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </summary>
        /// <example>7c9e6679-7425-40de-944b-e07fc1f90ae7</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// What the control applies to: `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).<br/>
        /// Example: api_key
        /// </summary>
        /// <example>api_key</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Fal.JsonConverters.ListOrganizationSpendingLocksResponseLockSubjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType SubjectType { get; set; }

        /// <summary>
        /// The key ID for an `api_key` subject. Null for `team` and `member`.<br/>
        /// Example: a1b2c3d4e5f6
        /// </summary>
        /// <example>a1b2c3d4e5f6</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_id")]
        public string? SubjectId { get; set; }

        /// <summary>
        /// Why the lock was placed<br/>
        /// Example: Monthly budget reached
        /// </summary>
        /// <example>Monthly budget reached</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Reason { get; set; }

        /// <summary>
        /// Whether the lock blocks spend now: not lifted, started, and before `ends_at`. Unlocking sets it to false.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_active")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsActive { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the lock took effect<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </summary>
        /// <example>2026-11-02T14:05:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("starts_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string StartsAt { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the lock lifts by itself, or null if it stays until unlocked<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ends_at")]
        public string? EndsAt { get; set; }

        /// <summary>
        /// Free-form data stored with the lock, up to 4 KiB<br/>
        /// Example: {"ticket":"OPS-1234"}
        /// </summary>
        /// <example>{"ticket":"OPS-1234"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Metadata { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the lock was created<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </summary>
        /// <example>2026-11-02T14:05:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the lock was last changed<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </summary>
        /// <example>2026-11-02T14:05:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedAt { get; set; }

        /// <summary>
        /// Username of the team the control belongs to<br/>
        /// Example: acme-ml-team
        /// </summary>
        /// <example>acme-ml-team</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_username")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamUsername { get; set; }

        /// <summary>
        /// Display name of the team the control belongs to<br/>
        /// Example: ML Research Team
        /// </summary>
        /// <example>ML Research Team</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        public string? TeamName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationSpendingLocksResponseLock" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for the lock<br/>
        /// Example: 7c9e6679-7425-40de-944b-e07fc1f90ae7
        /// </param>
        /// <param name="subjectType">
        /// What the control applies to: `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).<br/>
        /// Example: api_key
        /// </param>
        /// <param name="reason">
        /// Why the lock was placed<br/>
        /// Example: Monthly budget reached
        /// </param>
        /// <param name="isActive">
        /// Whether the lock blocks spend now: not lifted, started, and before `ends_at`. Unlocking sets it to false.<br/>
        /// Example: true
        /// </param>
        /// <param name="startsAt">
        /// ISO8601 timestamp when the lock took effect<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </param>
        /// <param name="metadata">
        /// Free-form data stored with the lock, up to 4 KiB<br/>
        /// Example: {"ticket":"OPS-1234"}
        /// </param>
        /// <param name="createdAt">
        /// ISO8601 timestamp when the lock was created<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </param>
        /// <param name="updatedAt">
        /// ISO8601 timestamp when the lock was last changed<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </param>
        /// <param name="teamUsername">
        /// Username of the team the control belongs to<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="subjectId">
        /// The key ID for an `api_key` subject. Null for `team` and `member`.<br/>
        /// Example: a1b2c3d4e5f6
        /// </param>
        /// <param name="endsAt">
        /// ISO8601 timestamp when the lock lifts by itself, or null if it stays until unlocked<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="teamName">
        /// Display name of the team the control belongs to<br/>
        /// Example: ML Research Team
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOrganizationSpendingLocksResponseLock(
            string id,
            global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType subjectType,
            string reason,
            bool isActive,
            string startsAt,
            object metadata,
            string createdAt,
            string updatedAt,
            string teamUsername,
            string? subjectId,
            string? endsAt,
            string? teamName)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.SubjectType = subjectType;
            this.SubjectId = subjectId;
            this.Reason = reason ?? throw new global::System.ArgumentNullException(nameof(reason));
            this.IsActive = isActive;
            this.StartsAt = startsAt ?? throw new global::System.ArgumentNullException(nameof(startsAt));
            this.EndsAt = endsAt;
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
            this.TeamUsername = teamUsername ?? throw new global::System.ArgumentNullException(nameof(teamUsername));
            this.TeamName = teamName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationSpendingLocksResponseLock" /> class.
        /// </summary>
        public ListOrganizationSpendingLocksResponseLock()
        {
        }

    }
}