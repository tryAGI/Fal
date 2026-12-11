
#nullable enable

namespace Fal
{
    /// <summary>
    /// Fields to change on a spending lock; omitted fields are kept
    /// </summary>
    public sealed partial class UpdateOrganizationSpendingLockRequest
    {
        /// <summary>
        /// Set to false to lift the lock for good. A lock past its ends_at already reads false; to extend it, send ends_at alone.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_active")]
        public bool? IsActive { get; set; }

        /// <summary>
        /// ISO8601 timestamp when the lock lifts by itself. Send null to keep it until unlocked.<br/>
        /// Example: 2026-12-01T00:00:00Z
        /// </summary>
        /// <example>2026-12-01T00:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ends_at")]
        public global::System.DateTime? EndsAt { get; set; }

        /// <summary>
        /// Why the lock is placed. Defaults to `spending_limit`.<br/>
        /// Example: Monthly budget reached
        /// </summary>
        /// <example>Monthly budget reached</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSpendingLockRequest" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOrganizationSpendingLockRequest(
            bool? isActive,
            global::System.DateTime? endsAt,
            string? reason)
        {
            this.IsActive = isActive;
            this.EndsAt = endsAt;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSpendingLockRequest" /> class.
        /// </summary>
        public UpdateOrganizationSpendingLockRequest()
        {
        }

    }
}