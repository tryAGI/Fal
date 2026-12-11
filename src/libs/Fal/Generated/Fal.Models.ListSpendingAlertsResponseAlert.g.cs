
#nullable enable

namespace Fal
{
    /// <summary>
    /// A spending alert
    /// </summary>
    public sealed partial class ListSpendingAlertsResponseAlert
    {
        /// <summary>
        /// Unique identifier for the alert<br/>
        /// Example: 0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f
        /// </summary>
        /// <example>0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// What the control applies to: `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).<br/>
        /// Example: api_key
        /// </summary>
        /// <example>api_key</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Fal.JsonConverters.ListSpendingAlertsResponseAlertSubjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Fal.ListSpendingAlertsResponseAlertSubjectType SubjectType { get; set; }

        /// <summary>
        /// The key ID for an `api_key` subject. Null for `team` and `member`.<br/>
        /// Example: a1b2c3d4e5f6
        /// </summary>
        /// <example>a1b2c3d4e5f6</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_id")]
        public string? SubjectId { get; set; }

        /// <summary>
        /// Window the threshold applies to, in UTC<br/>
        /// Example: monthly
        /// </summary>
        /// <example>monthly</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("period")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Fal.JsonConverters.ListSpendingAlertsResponseAlertPeriodJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Fal.ListSpendingAlertsResponseAlertPeriod Period { get; set; }

        /// <summary>
        /// Spend in the period, in US cents, that triggers the alert<br/>
        /// Example: 50000
        /// </summary>
        /// <example>50000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_cents")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ThresholdCents { get; set; }

        /// <summary>
        /// Whether the alert is checked<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsEnabled { get; set; }

        /// <summary>
        /// Whether reaching the threshold also places a spending lock on the subject<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("auto_lock")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AutoLock { get; set; }

        /// <summary>
        /// ISO8601 timestamp of the last time the alert fired<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </summary>
        /// <example>2026-11-02T14:05:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_triggered_at")]
        public string? LastTriggeredAt { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the alert was created<br/>
        /// Example: 2026-10-01T09:00:00Z
        /// </summary>
        /// <example>2026-10-01T09:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the alert was last changed<br/>
        /// Example: 2026-10-15T12:30:00Z
        /// </summary>
        /// <example>2026-10-15T12:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSpendingAlertsResponseAlert" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for the alert<br/>
        /// Example: 0f8b6c1e-3d2a-4b5c-9e7f-1a2b3c4d5e6f
        /// </param>
        /// <param name="subjectType">
        /// What the control applies to: `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).<br/>
        /// Example: api_key
        /// </param>
        /// <param name="period">
        /// Window the threshold applies to, in UTC<br/>
        /// Example: monthly
        /// </param>
        /// <param name="thresholdCents">
        /// Spend in the period, in US cents, that triggers the alert<br/>
        /// Example: 50000
        /// </param>
        /// <param name="isEnabled">
        /// Whether the alert is checked<br/>
        /// Example: true
        /// </param>
        /// <param name="autoLock">
        /// Whether reaching the threshold also places a spending lock on the subject<br/>
        /// Example: true
        /// </param>
        /// <param name="createdAt">
        /// ISO8601 timestamp when the alert was created<br/>
        /// Example: 2026-10-01T09:00:00Z
        /// </param>
        /// <param name="updatedAt">
        /// ISO8601 timestamp when the alert was last changed<br/>
        /// Example: 2026-10-15T12:30:00Z
        /// </param>
        /// <param name="subjectId">
        /// The key ID for an `api_key` subject. Null for `team` and `member`.<br/>
        /// Example: a1b2c3d4e5f6
        /// </param>
        /// <param name="lastTriggeredAt">
        /// ISO8601 timestamp of the last time the alert fired<br/>
        /// Example: 2026-11-02T14:05:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSpendingAlertsResponseAlert(
            string id,
            global::Fal.ListSpendingAlertsResponseAlertSubjectType subjectType,
            global::Fal.ListSpendingAlertsResponseAlertPeriod period,
            int thresholdCents,
            bool isEnabled,
            bool autoLock,
            string createdAt,
            string updatedAt,
            string? subjectId,
            string? lastTriggeredAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.SubjectType = subjectType;
            this.SubjectId = subjectId;
            this.Period = period;
            this.ThresholdCents = thresholdCents;
            this.IsEnabled = isEnabled;
            this.AutoLock = autoLock;
            this.LastTriggeredAt = lastTriggeredAt;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSpendingAlertsResponseAlert" /> class.
        /// </summary>
        public ListSpendingAlertsResponseAlert()
        {
        }

    }
}