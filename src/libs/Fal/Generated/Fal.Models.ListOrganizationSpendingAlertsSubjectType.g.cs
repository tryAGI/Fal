
#nullable enable

namespace Fal
{
    /// <summary>
    /// Only return controls on this kind of subject<br/>
    /// Example: api_key
    /// </summary>
    public enum ListOrganizationSpendingAlertsSubjectType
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
    public static class ListOrganizationSpendingAlertsSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOrganizationSpendingAlertsSubjectType value)
        {
            return value switch
            {
                ListOrganizationSpendingAlertsSubjectType.ApiKey => "api_key",
                ListOrganizationSpendingAlertsSubjectType.Member => "member",
                ListOrganizationSpendingAlertsSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOrganizationSpendingAlertsSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => ListOrganizationSpendingAlertsSubjectType.ApiKey,
                "member" => ListOrganizationSpendingAlertsSubjectType.Member,
                "team" => ListOrganizationSpendingAlertsSubjectType.Team,
                _ => null,
            };
        }
    }
}