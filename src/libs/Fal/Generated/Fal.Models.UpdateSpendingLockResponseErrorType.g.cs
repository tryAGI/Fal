
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum UpdateSpendingLockResponseErrorType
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
    public static class UpdateSpendingLockResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateSpendingLockResponseErrorType value)
        {
            return value switch
            {
                UpdateSpendingLockResponseErrorType.AuthorizationError => "authorization_error",
                UpdateSpendingLockResponseErrorType.NotFound => "not_found",
                UpdateSpendingLockResponseErrorType.NotImplemented => "not_implemented",
                UpdateSpendingLockResponseErrorType.RateLimited => "rate_limited",
                UpdateSpendingLockResponseErrorType.ServerError => "server_error",
                UpdateSpendingLockResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateSpendingLockResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => UpdateSpendingLockResponseErrorType.AuthorizationError,
                "not_found" => UpdateSpendingLockResponseErrorType.NotFound,
                "not_implemented" => UpdateSpendingLockResponseErrorType.NotImplemented,
                "rate_limited" => UpdateSpendingLockResponseErrorType.RateLimited,
                "server_error" => UpdateSpendingLockResponseErrorType.ServerError,
                "validation_error" => UpdateSpendingLockResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}