
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum DeleteSpendingLockResponseErrorType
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
    public static class DeleteSpendingLockResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteSpendingLockResponseErrorType value)
        {
            return value switch
            {
                DeleteSpendingLockResponseErrorType.AuthorizationError => "authorization_error",
                DeleteSpendingLockResponseErrorType.NotFound => "not_found",
                DeleteSpendingLockResponseErrorType.NotImplemented => "not_implemented",
                DeleteSpendingLockResponseErrorType.RateLimited => "rate_limited",
                DeleteSpendingLockResponseErrorType.ServerError => "server_error",
                DeleteSpendingLockResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteSpendingLockResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => DeleteSpendingLockResponseErrorType.AuthorizationError,
                "not_found" => DeleteSpendingLockResponseErrorType.NotFound,
                "not_implemented" => DeleteSpendingLockResponseErrorType.NotImplemented,
                "rate_limited" => DeleteSpendingLockResponseErrorType.RateLimited,
                "server_error" => DeleteSpendingLockResponseErrorType.ServerError,
                "validation_error" => DeleteSpendingLockResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}