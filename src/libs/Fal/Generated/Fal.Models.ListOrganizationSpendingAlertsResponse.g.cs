
#nullable enable

namespace Fal
{
    /// <summary>
    /// A page of spending alerts across the organization
    /// </summary>
    public sealed partial class ListOrganizationSpendingAlertsResponse
    {
        /// <summary>
        /// Cursor for the next page of results, null if no more pages
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Boolean indicating if more results are available (convenience field derived from next_cursor)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// Spending alerts across the organization's teams, newest first
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alerts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingAlertsResponseAlert> Alerts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationSpendingAlertsResponse" /> class.
        /// </summary>
        /// <param name="hasMore">
        /// Boolean indicating if more results are available (convenience field derived from next_cursor)
        /// </param>
        /// <param name="alerts">
        /// Spending alerts across the organization's teams, newest first
        /// </param>
        /// <param name="nextCursor">
        /// Cursor for the next page of results, null if no more pages
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOrganizationSpendingAlertsResponse(
            bool hasMore,
            global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingAlertsResponseAlert> alerts,
            string? nextCursor)
        {
            this.NextCursor = nextCursor;
            this.HasMore = hasMore;
            this.Alerts = alerts ?? throw new global::System.ArgumentNullException(nameof(alerts));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationSpendingAlertsResponse" /> class.
        /// </summary>
        public ListOrganizationSpendingAlertsResponse()
        {
        }

    }
}