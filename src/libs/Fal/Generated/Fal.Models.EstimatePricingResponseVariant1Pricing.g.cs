
#nullable enable

namespace Fal
{
    /// <summary>
    /// Whose prices cost_total uses. public: what every account is billed, list price or a promotion for everyone. account: your account's own prices and discounts, asked for with expand=account_pricing.
    /// </summary>
    public enum EstimatePricingResponseVariant1Pricing
    {
        /// <summary>
        /// what every account is billed, list price or a promotion for everyone. account: your account's own prices and discounts, asked for with expand=account_pricing.
        /// </summary>
        Account,
        /// <summary>
        /// what every account is billed, list price or a promotion for everyone. account: your account's own prices and discounts, asked for with expand=account_pricing.
        /// </summary>
        Public,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EstimatePricingResponseVariant1PricingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EstimatePricingResponseVariant1Pricing value)
        {
            return value switch
            {
                EstimatePricingResponseVariant1Pricing.Account => "account",
                EstimatePricingResponseVariant1Pricing.Public => "public",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EstimatePricingResponseVariant1Pricing? ToEnum(string value)
        {
            return value switch
            {
                "account" => EstimatePricingResponseVariant1Pricing.Account,
                "public" => EstimatePricingResponseVariant1Pricing.Public,
                _ => null,
            };
        }
    }
}