
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum UpdateOrganizationSpendingLockResponseErrorType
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
    public static class UpdateOrganizationSpendingLockResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateOrganizationSpendingLockResponseErrorType value)
        {
            return value switch
            {
                UpdateOrganizationSpendingLockResponseErrorType.AuthorizationError => "authorization_error",
                UpdateOrganizationSpendingLockResponseErrorType.NotFound => "not_found",
                UpdateOrganizationSpendingLockResponseErrorType.NotImplemented => "not_implemented",
                UpdateOrganizationSpendingLockResponseErrorType.RateLimited => "rate_limited",
                UpdateOrganizationSpendingLockResponseErrorType.ServerError => "server_error",
                UpdateOrganizationSpendingLockResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateOrganizationSpendingLockResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => UpdateOrganizationSpendingLockResponseErrorType.AuthorizationError,
                "not_found" => UpdateOrganizationSpendingLockResponseErrorType.NotFound,
                "not_implemented" => UpdateOrganizationSpendingLockResponseErrorType.NotImplemented,
                "rate_limited" => UpdateOrganizationSpendingLockResponseErrorType.RateLimited,
                "server_error" => UpdateOrganizationSpendingLockResponseErrorType.ServerError,
                "validation_error" => UpdateOrganizationSpendingLockResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}