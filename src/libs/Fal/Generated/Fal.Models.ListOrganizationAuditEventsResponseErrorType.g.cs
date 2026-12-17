
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum ListOrganizationAuditEventsResponseErrorType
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
    public static class ListOrganizationAuditEventsResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOrganizationAuditEventsResponseErrorType value)
        {
            return value switch
            {
                ListOrganizationAuditEventsResponseErrorType.AuthorizationError => "authorization_error",
                ListOrganizationAuditEventsResponseErrorType.NotFound => "not_found",
                ListOrganizationAuditEventsResponseErrorType.NotImplemented => "not_implemented",
                ListOrganizationAuditEventsResponseErrorType.RateLimited => "rate_limited",
                ListOrganizationAuditEventsResponseErrorType.ServerError => "server_error",
                ListOrganizationAuditEventsResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOrganizationAuditEventsResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => ListOrganizationAuditEventsResponseErrorType.AuthorizationError,
                "not_found" => ListOrganizationAuditEventsResponseErrorType.NotFound,
                "not_implemented" => ListOrganizationAuditEventsResponseErrorType.NotImplemented,
                "rate_limited" => ListOrganizationAuditEventsResponseErrorType.RateLimited,
                "server_error" => ListOrganizationAuditEventsResponseErrorType.ServerError,
                "validation_error" => ListOrganizationAuditEventsResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}