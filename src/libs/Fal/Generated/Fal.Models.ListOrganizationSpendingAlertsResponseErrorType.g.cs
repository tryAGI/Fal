
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum ListOrganizationSpendingAlertsResponseErrorType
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
    public static class ListOrganizationSpendingAlertsResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOrganizationSpendingAlertsResponseErrorType value)
        {
            return value switch
            {
                ListOrganizationSpendingAlertsResponseErrorType.AuthorizationError => "authorization_error",
                ListOrganizationSpendingAlertsResponseErrorType.NotFound => "not_found",
                ListOrganizationSpendingAlertsResponseErrorType.NotImplemented => "not_implemented",
                ListOrganizationSpendingAlertsResponseErrorType.RateLimited => "rate_limited",
                ListOrganizationSpendingAlertsResponseErrorType.ServerError => "server_error",
                ListOrganizationSpendingAlertsResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOrganizationSpendingAlertsResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => ListOrganizationSpendingAlertsResponseErrorType.AuthorizationError,
                "not_found" => ListOrganizationSpendingAlertsResponseErrorType.NotFound,
                "not_implemented" => ListOrganizationSpendingAlertsResponseErrorType.NotImplemented,
                "rate_limited" => ListOrganizationSpendingAlertsResponseErrorType.RateLimited,
                "server_error" => ListOrganizationSpendingAlertsResponseErrorType.ServerError,
                "validation_error" => ListOrganizationSpendingAlertsResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}