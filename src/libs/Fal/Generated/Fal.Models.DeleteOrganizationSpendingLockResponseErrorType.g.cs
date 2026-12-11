
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum DeleteOrganizationSpendingLockResponseErrorType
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
    public static class DeleteOrganizationSpendingLockResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteOrganizationSpendingLockResponseErrorType value)
        {
            return value switch
            {
                DeleteOrganizationSpendingLockResponseErrorType.AuthorizationError => "authorization_error",
                DeleteOrganizationSpendingLockResponseErrorType.NotFound => "not_found",
                DeleteOrganizationSpendingLockResponseErrorType.NotImplemented => "not_implemented",
                DeleteOrganizationSpendingLockResponseErrorType.RateLimited => "rate_limited",
                DeleteOrganizationSpendingLockResponseErrorType.ServerError => "server_error",
                DeleteOrganizationSpendingLockResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteOrganizationSpendingLockResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => DeleteOrganizationSpendingLockResponseErrorType.AuthorizationError,
                "not_found" => DeleteOrganizationSpendingLockResponseErrorType.NotFound,
                "not_implemented" => DeleteOrganizationSpendingLockResponseErrorType.NotImplemented,
                "rate_limited" => DeleteOrganizationSpendingLockResponseErrorType.RateLimited,
                "server_error" => DeleteOrganizationSpendingLockResponseErrorType.ServerError,
                "validation_error" => DeleteOrganizationSpendingLockResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}