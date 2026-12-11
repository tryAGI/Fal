
#nullable enable

namespace Fal
{
    /// <summary>
    /// A page of spending locks across the organization
    /// </summary>
    public sealed partial class ListOrganizationSpendingLocksResponse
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
        /// Spending locks across the organization's teams, newest first
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("locks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingLocksResponseLock> Locks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationSpendingLocksResponse" /> class.
        /// </summary>
        /// <param name="hasMore">
        /// Boolean indicating if more results are available (convenience field derived from next_cursor)
        /// </param>
        /// <param name="locks">
        /// Spending locks across the organization's teams, newest first
        /// </param>
        /// <param name="nextCursor">
        /// Cursor for the next page of results, null if no more pages
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOrganizationSpendingLocksResponse(
            bool hasMore,
            global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingLocksResponseLock> locks,
            string? nextCursor)
        {
            this.NextCursor = nextCursor;
            this.HasMore = hasMore;
            this.Locks = locks ?? throw new global::System.ArgumentNullException(nameof(locks));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationSpendingLocksResponse" /> class.
        /// </summary>
        public ListOrganizationSpendingLocksResponse()
        {
        }

    }
}