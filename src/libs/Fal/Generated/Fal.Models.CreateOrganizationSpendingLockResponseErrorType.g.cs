
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum CreateOrganizationSpendingLockResponseErrorType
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
    public static class CreateOrganizationSpendingLockResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateOrganizationSpendingLockResponseErrorType value)
        {
            return value switch
            {
                CreateOrganizationSpendingLockResponseErrorType.AuthorizationError => "authorization_error",
                CreateOrganizationSpendingLockResponseErrorType.NotFound => "not_found",
                CreateOrganizationSpendingLockResponseErrorType.NotImplemented => "not_implemented",
                CreateOrganizationSpendingLockResponseErrorType.RateLimited => "rate_limited",
                CreateOrganizationSpendingLockResponseErrorType.ServerError => "server_error",
                CreateOrganizationSpendingLockResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateOrganizationSpendingLockResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => CreateOrganizationSpendingLockResponseErrorType.AuthorizationError,
                "not_found" => CreateOrganizationSpendingLockResponseErrorType.NotFound,
                "not_implemented" => CreateOrganizationSpendingLockResponseErrorType.NotImplemented,
                "rate_limited" => CreateOrganizationSpendingLockResponseErrorType.RateLimited,
                "server_error" => CreateOrganizationSpendingLockResponseErrorType.ServerError,
                "validation_error" => CreateOrganizationSpendingLockResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}