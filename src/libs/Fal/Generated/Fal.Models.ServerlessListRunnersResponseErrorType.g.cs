
#nullable enable

namespace Fal
{
    /// <summary>
    /// The category of error that occurred
    /// </summary>
    public enum ServerlessListRunnersResponseErrorType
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
    public static class ServerlessListRunnersResponseErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServerlessListRunnersResponseErrorType value)
        {
            return value switch
            {
                ServerlessListRunnersResponseErrorType.AuthorizationError => "authorization_error",
                ServerlessListRunnersResponseErrorType.NotFound => "not_found",
                ServerlessListRunnersResponseErrorType.NotImplemented => "not_implemented",
                ServerlessListRunnersResponseErrorType.RateLimited => "rate_limited",
                ServerlessListRunnersResponseErrorType.ServerError => "server_error",
                ServerlessListRunnersResponseErrorType.ValidationError => "validation_error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServerlessListRunnersResponseErrorType? ToEnum(string value)
        {
            return value switch
            {
                "authorization_error" => ServerlessListRunnersResponseErrorType.AuthorizationError,
                "not_found" => ServerlessListRunnersResponseErrorType.NotFound,
                "not_implemented" => ServerlessListRunnersResponseErrorType.NotImplemented,
                "rate_limited" => ServerlessListRunnersResponseErrorType.RateLimited,
                "server_error" => ServerlessListRunnersResponseErrorType.ServerError,
                "validation_error" => ServerlessListRunnersResponseErrorType.ValidationError,
                _ => null,
            };
        }
    }
}