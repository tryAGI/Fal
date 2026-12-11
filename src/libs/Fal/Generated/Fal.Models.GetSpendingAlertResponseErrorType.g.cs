
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum GetSpendingAlertResponseErrorType
    {
        /// <summary>
        ///
        /// </summary>
        AuthorizationError,
        /// <summary>
        ///
        /// </summary>
        NotFound,
        /// <summary>
        ///
        /// </summary>
        NotImplemented,
        /// <summary>
        ///
        /// </summary>
        RateLimited,
        /// <summary>
        ///
        /// </summary>
        ServerError,
        /// <summary>
        ///
        /// </summary>
        ValidationError,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetSpendingAlertResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpendingAlertResponseErrorType value)
        {
            return value switch
            {
                GetSpendingAlertResponseErrorType.AuthorizationError => "authorization_error",
                GetSpendingAlertResponseErrorType.NotFound => "not_found",
                GetSpendingAlertResponseErrorType.NotImplemented => "not_implemented",
                GetSpendingAlertResponseErrorType.RateLimited => "rate_limited",
                GetSpendingAlertResponseErrorType.ServerError => "server_error",
                GetSpendingAlertResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpendingAlertResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => GetSpendingAlertResponseErrorType.AuthorizationError,
                "not_found" => GetSpendingAlertResponseErrorType.NotFound,
                "not_implemented" => GetSpendingAlertResponseErrorType.NotImplemented,
                "rate_limited" => GetSpendingAlertResponseErrorType.RateLimited,
                "server_error" => GetSpendingAlertResponseErrorType.ServerError,
                "validation_error" => GetSpendingAlertResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}