
#nullable enable

namespace Fal
{
    /// <summary>
    /// A spending alert to create on a team in the organization
    /// </summary>
    public sealed partial class CreateOrganizationSpendingAlertRequest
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Fal.JsonConverters.CreateOrganizationSpendingAlertRequestSubjectTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Fal.CreateOrganizationSpendingAlertRequestSubjectType SubjectType { get; set; }

        /// <summary>
        /// The key ID for an `api_key` subject. Omit it for `team`: the control covers the team it is created on.<br/>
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Fal.JsonConverters.CreateOrganizationSpendingAlertRequestPeriodJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Fal.CreateOrganizationSpendingAlertRequestPeriod Period { get; set; }

        /// <summary>
        /// Spend in the period, in US cents, that triggers the alert<br/>
        /// Example: 50000
        /// </summary>
        /// <example>50000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_cents")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ThresholdCents { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateOrganizationSpendingAlertRequest" /> class.
        /// </summary>
        /// <param name="teamUsername">
        /// Username of a team in your organization, or of the organization itself<br/>
        /// Example: acme-ml-team
        /// </param>
        /// <param name="subjectType">
        /// What the control applies to: `team` covers all spend on the team, `api_key` one API key. Controls on a member are made in the dashboard.<br/>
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
        /// <param name="subjectId">
        /// The key ID for an `api_key` subject. Omit it for `team`: the control covers the team it is created on.<br/>
        /// Example: a1b2c3d4e5f6
        /// </param>
        /// <param name="autoLock">
        /// Also place a spending lock on the subject when the threshold is reached. Defaults to false; needs spending locks enabled on the account.<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateOrganizationSpendingAlertRequest(
            string teamUsername,
            global::Fal.CreateOrganizationSpendingAlertRequestSubjectType subjectType,
            global::Fal.CreateOrganizationSpendingAlertRequestPeriod period,
            int thresholdCents,
            string? subjectId,
            bool? autoLock)
        {
            this.TeamUsername = teamUsername ?? throw new global::System.ArgumentNullException(nameof(teamUsername));
            this.SubjectType = subjectType;
            this.SubjectId = subjectId;
            this.Period = period;
            this.ThresholdCents = thresholdCents;
            this.AutoLock = autoLock;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrganizationSpendingAlertRequest" /> class.
        /// </summary>
        public CreateOrganizationSpendingAlertRequest()
        {
        }

    }
}