
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum GetSpendingLockResponseErrorType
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
    public static class GetSpendingLockResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpendingLockResponseErrorType value)
        {
            return value switch
            {
                GetSpendingLockResponseErrorType.AuthorizationError => "authorization_error",
                GetSpendingLockResponseErrorType.NotFound => "not_found",
                GetSpendingLockResponseErrorType.NotImplemented => "not_implemented",
                GetSpendingLockResponseErrorType.RateLimited => "rate_limited",
                GetSpendingLockResponseErrorType.ServerError => "server_error",
                GetSpendingLockResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpendingLockResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => GetSpendingLockResponseErrorType.AuthorizationError,
                "not_found" => GetSpendingLockResponseErrorType.NotFound,
                "not_implemented" => GetSpendingLockResponseErrorType.NotImplemented,
                "rate_limited" => GetSpendingLockResponseErrorType.RateLimited,
                "server_error" => GetSpendingLockResponseErrorType.ServerError,
                "validation_error" => GetSpendingLockResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}