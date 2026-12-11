
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum DeleteOrganizationSpendingAlertResponseErrorType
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
    public static class DeleteOrganizationSpendingAlertResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteOrganizationSpendingAlertResponseErrorType value)
        {
            return value switch
            {
                DeleteOrganizationSpendingAlertResponseErrorType.AuthorizationError => "authorization_error",
                DeleteOrganizationSpendingAlertResponseErrorType.NotFound => "not_found",
                DeleteOrganizationSpendingAlertResponseErrorType.NotImplemented => "not_implemented",
                DeleteOrganizationSpendingAlertResponseErrorType.RateLimited => "rate_limited",
                DeleteOrganizationSpendingAlertResponseErrorType.ServerError => "server_error",
                DeleteOrganizationSpendingAlertResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteOrganizationSpendingAlertResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => DeleteOrganizationSpendingAlertResponseErrorType.AuthorizationError,
                "not_found" => DeleteOrganizationSpendingAlertResponseErrorType.NotFound,
                "not_implemented" => DeleteOrganizationSpendingAlertResponseErrorType.NotImplemented,
                "rate_limited" => DeleteOrganizationSpendingAlertResponseErrorType.RateLimited,
                "server_error" => DeleteOrganizationSpendingAlertResponseErrorType.ServerError,
                "validation_error" => DeleteOrganizationSpendingAlertResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}