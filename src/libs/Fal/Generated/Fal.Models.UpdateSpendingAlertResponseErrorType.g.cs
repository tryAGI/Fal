
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum UpdateSpendingAlertResponseErrorType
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
    public static class UpdateSpendingAlertResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateSpendingAlertResponseErrorType value)
        {
            return value switch
            {
                UpdateSpendingAlertResponseErrorType.AuthorizationError => "authorization_error",
                UpdateSpendingAlertResponseErrorType.NotFound => "not_found",
                UpdateSpendingAlertResponseErrorType.NotImplemented => "not_implemented",
                UpdateSpendingAlertResponseErrorType.RateLimited => "rate_limited",
                UpdateSpendingAlertResponseErrorType.ServerError => "server_error",
                UpdateSpendingAlertResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateSpendingAlertResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => UpdateSpendingAlertResponseErrorType.AuthorizationError,
                "not_found" => UpdateSpendingAlertResponseErrorType.NotFound,
                "not_implemented" => UpdateSpendingAlertResponseErrorType.NotImplemented,
                "rate_limited" => UpdateSpendingAlertResponseErrorType.RateLimited,
                "server_error" => UpdateSpendingAlertResponseErrorType.ServerError,
                "validation_error" => UpdateSpendingAlertResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}