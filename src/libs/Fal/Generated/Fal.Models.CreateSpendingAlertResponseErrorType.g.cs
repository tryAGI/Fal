
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum CreateSpendingAlertResponseErrorType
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
    public static class CreateSpendingAlertResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendingAlertResponseErrorType value)
        {
            return value switch
            {
                CreateSpendingAlertResponseErrorType.AuthorizationError => "authorization_error",
                CreateSpendingAlertResponseErrorType.NotFound => "not_found",
                CreateSpendingAlertResponseErrorType.NotImplemented => "not_implemented",
                CreateSpendingAlertResponseErrorType.RateLimited => "rate_limited",
                CreateSpendingAlertResponseErrorType.ServerError => "server_error",
                CreateSpendingAlertResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendingAlertResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => CreateSpendingAlertResponseErrorType.AuthorizationError,
                "not_found" => CreateSpendingAlertResponseErrorType.NotFound,
                "not_implemented" => CreateSpendingAlertResponseErrorType.NotImplemented,
                "rate_limited" => CreateSpendingAlertResponseErrorType.RateLimited,
                "server_error" => CreateSpendingAlertResponseErrorType.ServerError,
                "validation_error" => CreateSpendingAlertResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}