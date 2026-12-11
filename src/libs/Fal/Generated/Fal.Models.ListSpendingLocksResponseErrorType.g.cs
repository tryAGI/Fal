
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum ListSpendingLocksResponseErrorType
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
    public static class ListSpendingLocksResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSpendingLocksResponseErrorType value)
        {
            return value switch
            {
                ListSpendingLocksResponseErrorType.AuthorizationError => "authorization_error",
                ListSpendingLocksResponseErrorType.NotFound => "not_found",
                ListSpendingLocksResponseErrorType.NotImplemented => "not_implemented",
                ListSpendingLocksResponseErrorType.RateLimited => "rate_limited",
                ListSpendingLocksResponseErrorType.ServerError => "server_error",
                ListSpendingLocksResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSpendingLocksResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => ListSpendingLocksResponseErrorType.AuthorizationError,
                "not_found" => ListSpendingLocksResponseErrorType.NotFound,
                "not_implemented" => ListSpendingLocksResponseErrorType.NotImplemented,
                "rate_limited" => ListSpendingLocksResponseErrorType.RateLimited,
                "server_error" => ListSpendingLocksResponseErrorType.ServerError,
                "validation_error" => ListSpendingLocksResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}