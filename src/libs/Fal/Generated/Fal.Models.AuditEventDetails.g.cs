
#nullable enable

namespace Fal
{
    /// <summary>
    /// Event-specific context. New fields can appear over time, so ignore fields you do not know.
    /// </summary>
    public sealed partial class AuditEventDetails
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}