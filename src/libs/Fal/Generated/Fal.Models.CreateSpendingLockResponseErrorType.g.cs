
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum CreateSpendingLockResponseErrorType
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
    public static class CreateSpendingLockResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendingLockResponseErrorType value)
        {
            return value switch
            {
                CreateSpendingLockResponseErrorType.AuthorizationError => "authorization_error",
                CreateSpendingLockResponseErrorType.NotFound => "not_found",
                CreateSpendingLockResponseErrorType.NotImplemented => "not_implemented",
                CreateSpendingLockResponseErrorType.RateLimited => "rate_limited",
                CreateSpendingLockResponseErrorType.ServerError => "server_error",
                CreateSpendingLockResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendingLockResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => CreateSpendingLockResponseErrorType.AuthorizationError,
                "not_found" => CreateSpendingLockResponseErrorType.NotFound,
                "not_implemented" => CreateSpendingLockResponseErrorType.NotImplemented,
                "rate_limited" => CreateSpendingLockResponseErrorType.RateLimited,
                "server_error" => CreateSpendingLockResponseErrorType.ServerError,
                "validation_error" => CreateSpendingLockResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}