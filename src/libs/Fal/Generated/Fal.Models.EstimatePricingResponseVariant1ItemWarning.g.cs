
#nullable enable

namespace Fal
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EstimatePricingResponseVariant1ItemWarning
    {
        /// <summary>
        /// Machine-readable warning type; new types can be added. quantity_unavailable: a quantity can't be predicted from the input, so cost_subtotal sums only what can. discount_unavailable: the price is known but the discount isn't, so cost_discount and cost_total are null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// What the warning means.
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
        /// Initializes a new instance of the <see cref="EstimatePricingResponseVariant1ItemWarning" /> class.
        /// </summary>
        /// <param name="type">
        /// Machine-readable warning type; new types can be added. quantity_unavailable: a quantity can't be predicted from the input, so cost_subtotal sums only what can. discount_unavailable: the price is known but the discount isn't, so cost_discount and cost_total are null.
        /// </param>
        /// <param name="message">
        /// What the warning means.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EstimatePricingResponseVariant1ItemWarning(
            string type,
            string message)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EstimatePricingResponseVariant1ItemWarning" /> class.
        /// </summary>
        public EstimatePricingResponseVariant1ItemWarning()
        {
        }

    }
}