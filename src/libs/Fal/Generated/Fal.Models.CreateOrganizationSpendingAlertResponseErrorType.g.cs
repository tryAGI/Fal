
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum CreateOrganizationSpendingAlertResponseErrorType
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
    public static class CreateOrganizationSpendingAlertResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateOrganizationSpendingAlertResponseErrorType value)
        {
            return value switch
            {
                CreateOrganizationSpendingAlertResponseErrorType.AuthorizationError => "authorization_error",
                CreateOrganizationSpendingAlertResponseErrorType.NotFound => "not_found",
                CreateOrganizationSpendingAlertResponseErrorType.NotImplemented => "not_implemented",
                CreateOrganizationSpendingAlertResponseErrorType.RateLimited => "rate_limited",
                CreateOrganizationSpendingAlertResponseErrorType.ServerError => "server_error",
                CreateOrganizationSpendingAlertResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateOrganizationSpendingAlertResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => CreateOrganizationSpendingAlertResponseErrorType.AuthorizationError,
                "not_found" => CreateOrganizationSpendingAlertResponseErrorType.NotFound,
                "not_implemented" => CreateOrganizationSpendingAlertResponseErrorType.NotImplemented,
                "rate_limited" => CreateOrganizationSpendingAlertResponseErrorType.RateLimited,
                "server_error" => CreateOrganizationSpendingAlertResponseErrorType.ServerError,
                "validation_error" => CreateOrganizationSpendingAlertResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}