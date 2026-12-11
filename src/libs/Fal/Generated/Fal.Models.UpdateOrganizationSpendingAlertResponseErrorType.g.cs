
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum UpdateOrganizationSpendingAlertResponseErrorType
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
    public static class UpdateOrganizationSpendingAlertResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateOrganizationSpendingAlertResponseErrorType value)
        {
            return value switch
            {
                UpdateOrganizationSpendingAlertResponseErrorType.AuthorizationError => "authorization_error",
                UpdateOrganizationSpendingAlertResponseErrorType.NotFound => "not_found",
                UpdateOrganizationSpendingAlertResponseErrorType.NotImplemented => "not_implemented",
                UpdateOrganizationSpendingAlertResponseErrorType.RateLimited => "rate_limited",
                UpdateOrganizationSpendingAlertResponseErrorType.ServerError => "server_error",
                UpdateOrganizationSpendingAlertResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateOrganizationSpendingAlertResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => UpdateOrganizationSpendingAlertResponseErrorType.AuthorizationError,
                "not_found" => UpdateOrganizationSpendingAlertResponseErrorType.NotFound,
                "not_implemented" => UpdateOrganizationSpendingAlertResponseErrorType.NotImplemented,
                "rate_limited" => UpdateOrganizationSpendingAlertResponseErrorType.RateLimited,
                "server_error" => UpdateOrganizationSpendingAlertResponseErrorType.ServerError,
                "validation_error" => UpdateOrganizationSpendingAlertResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}