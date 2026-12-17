
#nullable enable

namespace Fal
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AuditEvent
    {
        /// <summary>
        /// Unique event identifier. Use it to deduplicate events.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EventId { get; set; }

        /// <summary>
        /// ISO 8601 time of the event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Timestamp { get; set; }

        /// <summary>
        /// Always `activity`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EventDomain { get; set; }

        /// <summary>
        /// The event type, for example `api_key.created`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EventType { get; set; }

        /// <summary>
        /// `success`, `failure`, or `denied`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Outcome { get; set; }

        /// <summary>
        /// The account the event belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_id")]
        public string? AccountId { get; set; }

        /// <summary>
        /// The organization that contains the account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_id")]
        public string? OrgId { get; set; }

        /// <summary>
        /// The kind of actor. One of `session`, `api_key`, `fal_jwt`, `agent`, `staff`, `system`, `external`, or `unknown`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AuthType { get; set; }

        /// <summary>
        /// The actor identifier, for example a sign-in subject or an API key ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_id")]
        public string? AuthId { get; set; }

        /// <summary>
        /// The kind of object that changed, for example `api_key`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_type")]
        public string? TargetType { get; set; }

        /// <summary>
        /// The object that changed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_id")]
        public string? TargetId { get; set; }

        /// <summary>
        /// Event-specific context. New fields can appear over time, so ignore fields you do not know.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Details { get; set; }

        /// <summary>
        /// A short summary of the event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditEvent" /> class.
        /// </summary>
        /// <param name="eventId">
        /// Unique event identifier. Use it to deduplicate events.
        /// </param>
        /// <param name="timestamp">
        /// ISO 8601 time of the event.
        /// </param>
        /// <param name="eventDomain">
        /// Always `activity`.
        /// </param>
        /// <param name="eventType">
        /// The event type, for example `api_key.created`.
        /// </param>
        /// <param name="outcome">
        /// `success`, `failure`, or `denied`.
        /// </param>
        /// <param name="authType">
        /// The kind of actor. One of `session`, `api_key`, `fal_jwt`, `agent`, `staff`, `system`, `external`, or `unknown`.
        /// </param>
        /// <param name="details">
        /// Event-specific context. New fields can appear over time, so ignore fields you do not know.
        /// </param>
        /// <param name="message">
        /// A short summary of the event.
        /// </param>
        /// <param name="accountId">
        /// The account the event belongs to.
        /// </param>
        /// <param name="orgId">
        /// The organization that contains the account.
        /// </param>
        /// <param name="authId">
        /// The actor identifier, for example a sign-in subject or an API key ID.
        /// </param>
        /// <param name="targetType">
        /// The kind of object that changed, for example `api_key`.
        /// </param>
        /// <param name="targetId">
        /// The object that changed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditEvent(
            string eventId,
            string timestamp,
            string eventDomain,
            string eventType,
            string outcome,
            string authType,
            object details,
            string message,
            string? accountId,
            string? orgId,
            string? authId,
            string? targetType,
            string? targetId)
        {
            this.EventId = eventId ?? throw new global::System.ArgumentNullException(nameof(eventId));
            this.Timestamp = timestamp ?? throw new global::System.ArgumentNullException(nameof(timestamp));
            this.EventDomain = eventDomain ?? throw new global::System.ArgumentNullException(nameof(eventDomain));
            this.EventType = eventType ?? throw new global::System.ArgumentNullException(nameof(eventType));
            this.Outcome = outcome ?? throw new global::System.ArgumentNullException(nameof(outcome));
            this.AccountId = accountId;
            this.OrgId = orgId;
            this.AuthType = authType ?? throw new global::System.ArgumentNullException(nameof(authType));
            this.AuthId = authId;
            this.TargetType = targetType;
            this.TargetId = targetId;
            this.Details = details ?? throw new global::System.ArgumentNullException(nameof(details));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditEvent" /> class.
        /// </summary>
        public AuditEvent()
        {
        }

    }
}