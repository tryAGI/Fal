
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum ListOrganizationSpendingLocksResponseErrorType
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
    public static class ListOrganizationSpendingLocksResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOrganizationSpendingLocksResponseErrorType value)
        {
            return value switch
            {
                ListOrganizationSpendingLocksResponseErrorType.AuthorizationError => "authorization_error",
                ListOrganizationSpendingLocksResponseErrorType.NotFound => "not_found",
                ListOrganizationSpendingLocksResponseErrorType.NotImplemented => "not_implemented",
                ListOrganizationSpendingLocksResponseErrorType.RateLimited => "rate_limited",
                ListOrganizationSpendingLocksResponseErrorType.ServerError => "server_error",
                ListOrganizationSpendingLocksResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOrganizationSpendingLocksResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => ListOrganizationSpendingLocksResponseErrorType.AuthorizationError,
                "not_found" => ListOrganizationSpendingLocksResponseErrorType.NotFound,
                "not_implemented" => ListOrganizationSpendingLocksResponseErrorType.NotImplemented,
                "rate_limited" => ListOrganizationSpendingLocksResponseErrorType.RateLimited,
                "server_error" => ListOrganizationSpendingLocksResponseErrorType.ServerError,
                "validation_error" => ListOrganizationSpendingLocksResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}