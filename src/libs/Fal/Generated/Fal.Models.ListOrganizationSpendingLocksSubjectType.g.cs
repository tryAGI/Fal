
#nullable enable

namespace Fal
{
    /// <summary>
    /// Only return controls on this kind of subject<br/>
    /// Example: api_key
    /// </summary>
    public enum ListOrganizationSpendingLocksSubjectType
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
    public static class ListOrganizationSpendingLocksSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOrganizationSpendingLocksSubjectType value)
        {
            return value switch
            {
                ListOrganizationSpendingLocksSubjectType.ApiKey => "api_key",
                ListOrganizationSpendingLocksSubjectType.Member => "member",
                ListOrganizationSpendingLocksSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOrganizationSpendingLocksSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => ListOrganizationSpendingLocksSubjectType.ApiKey,
                "member" => ListOrganizationSpendingLocksSubjectType.Member,
                "team" => ListOrganizationSpendingLocksSubjectType.Team,
                _ => null,
            };
        }
    }
}