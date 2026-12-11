
#nullable enable

namespace Fal
{
    /// <summary>
    /// Free-form data to store with the lock, up to 4 KiB<br/>
    /// Example: {"ticket":"OPS-1234"}
    /// </summary>
    public sealed partial class CreateOrganizationSpendingLockRequestMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}