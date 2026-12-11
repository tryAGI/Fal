
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum DeleteSpendingAlertResponseErrorType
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
    public static class DeleteSpendingAlertResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteSpendingAlertResponseErrorType value)
        {
            return value switch
            {
                DeleteSpendingAlertResponseErrorType.AuthorizationError => "authorization_error",
                DeleteSpendingAlertResponseErrorType.NotFound => "not_found",
                DeleteSpendingAlertResponseErrorType.NotImplemented => "not_implemented",
                DeleteSpendingAlertResponseErrorType.RateLimited => "rate_limited",
                DeleteSpendingAlertResponseErrorType.ServerError => "server_error",
                DeleteSpendingAlertResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteSpendingAlertResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => DeleteSpendingAlertResponseErrorType.AuthorizationError,
                "not_found" => DeleteSpendingAlertResponseErrorType.NotFound,
                "not_implemented" => DeleteSpendingAlertResponseErrorType.NotImplemented,
                "rate_limited" => DeleteSpendingAlertResponseErrorType.RateLimited,
                "server_error" => DeleteSpendingAlertResponseErrorType.ServerError,
                "validation_error" => DeleteSpendingAlertResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}