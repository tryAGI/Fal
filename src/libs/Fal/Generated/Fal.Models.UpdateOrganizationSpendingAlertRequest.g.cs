
#nullable enable

namespace Fal
{
    /// <summary>
    /// Fields to change on a spending alert; omitted fields are kept
    /// </summary>
    public sealed partial class UpdateOrganizationSpendingAlertRequest
    {
        /// <summary>
        /// Spend in the period, in US cents, that triggers the alert<br/>
        /// Example: 50000
        /// </summary>
        /// <example>50000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_cents")]
        public int? ThresholdCents { get; set; }

        /// <summary>
        /// Turn the alert on or off<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Also place a spending lock on the subject when the threshold is reached. Defaults to false; needs spending locks enabled on the account.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("auto_lock")]
        public bool? AutoLock { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSpendingAlertRequest" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOrganizationSpendingAlertRequest(
            int? thresholdCents,
            bool? isEnabled,
            bool? autoLock)
        {
            this.ThresholdCents = thresholdCents;
            this.IsEnabled = isEnabled;
            this.AutoLock = autoLock;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationSpendingAlertRequest" /> class.
        /// </summary>
        public UpdateOrganizationSpendingAlertRequest()
        {
        }

    }
}