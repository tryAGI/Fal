
#nullable enable

namespace Fal
{
    /// <summary>
    /// Only return controls on this kind of subject<br/>
    /// Example: api_key
    /// </summary>
    public enum ListSpendingAlertsSubjectType
    {
        /// <summary>
        ///
        /// </summary>
        ApiKey,
        /// <summary>
        ///
        /// </summary>
        Member,
        /// <summary>
        ///
        /// </summary>
        Team,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListSpendingAlertsSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSpendingAlertsSubjectType value)
        {
            return value switch
            {
                ListSpendingAlertsSubjectType.ApiKey => "api_key",
                ListSpendingAlertsSubjectType.Member => "member",
                ListSpendingAlertsSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSpendingAlertsSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => ListSpendingAlertsSubjectType.ApiKey,
                "member" => ListSpendingAlertsSubjectType.Member,
                "team" => ListSpendingAlertsSubjectType.Team,
                _ => null,
            };
        }
    }
}