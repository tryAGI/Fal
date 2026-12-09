
#nullable enable

namespace Fal
{
    /// <summary>
    /// Machine-readable reason. not_supported: the endpoint has no request estimates yet. estimate_unavailable: fal can't estimate the endpoint right now.
    /// </summary>
    public enum EstimatePricingResponseVariant1ItemErrorType
    {
        /// <summary>
        ///
        /// </summary>
        EndpointNotFound,
        /// <summary>
        /// the endpoint has no request estimates yet. estimate_unavailable: fal can't estimate the endpoint right now.
        /// </summary>
        EstimateUnavailable,
        /// <summary>
        ///
        /// </summary>
        InvalidInput,
        /// <summary>
        /// the endpoint has no request estimates yet. estimate_unavailable: fal can't estimate the endpoint right now.
        /// </summary>
        NotSupported,
        /// <summary>
        ///
        /// </summary>
        QuantityUnavailable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EstimatePricingResponseVariant1ItemErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EstimatePricingResponseVariant1ItemErrorType value)
        {
            return value switch
            {
                EstimatePricingResponseVariant1ItemErrorType.EndpointNotFound => "endpoint_not_found",
                EstimatePricingResponseVariant1ItemErrorType.EstimateUnavailable => "estimate_unavailable",
                EstimatePricingResponseVariant1ItemErrorType.InvalidInput => "invalid_input",
                EstimatePricingResponseVariant1ItemErrorType.NotSupported => "not_supported",
                EstimatePricingResponseVariant1ItemErrorType.QuantityUnavailable => "quantity_unavailable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EstimatePricingResponseVariant1ItemErrorType? ToEnum(string value)
        {
            return value switch
            {
                "endpoint_not_found" => EstimatePricingResponseVariant1ItemErrorType.EndpointNotFound,
                "estimate_unavailable" => EstimatePricingResponseVariant1ItemErrorType.EstimateUnavailable,
                "invalid_input" => EstimatePricingResponseVariant1ItemErrorType.InvalidInput,
                "not_supported" => EstimatePricingResponseVariant1ItemErrorType.NotSupported,
                "quantity_unavailable" => EstimatePricingResponseVariant1ItemErrorType.QuantityUnavailable,
                _ => null,
            };
        }
    }
}