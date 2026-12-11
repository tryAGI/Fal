
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum ListSpendingAlertsResponseErrorType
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
    public static class ListSpendingAlertsResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSpendingAlertsResponseErrorType value)
        {
            return value switch
            {
                ListSpendingAlertsResponseErrorType.AuthorizationError => "authorization_error",
                ListSpendingAlertsResponseErrorType.NotFound => "not_found",
                ListSpendingAlertsResponseErrorType.NotImplemented => "not_implemented",
                ListSpendingAlertsResponseErrorType.RateLimited => "rate_limited",
                ListSpendingAlertsResponseErrorType.ServerError => "server_error",
                ListSpendingAlertsResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSpendingAlertsResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => ListSpendingAlertsResponseErrorType.AuthorizationError,
                "not_found" => ListSpendingAlertsResponseErrorType.NotFound,
                "not_implemented" => ListSpendingAlertsResponseErrorType.NotImplemented,
                "rate_limited" => ListSpendingAlertsResponseErrorType.RateLimited,
                "server_error" => ListSpendingAlertsResponseErrorType.ServerError,
                "validation_error" => ListSpendingAlertsResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}