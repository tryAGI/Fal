
#nullable enable

namespace Fal
{
    /// <summary>
    /// Only return controls on this kind of subject<br/>
    /// Example: api_key
    /// </summary>
    public enum ListSpendingLocksSubjectType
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
    public static class ListSpendingLocksSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSpendingLocksSubjectType value)
        {
            return value switch
            {
                ListSpendingLocksSubjectType.ApiKey => "api_key",
                ListSpendingLocksSubjectType.Member => "member",
                ListSpendingLocksSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSpendingLocksSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => ListSpendingLocksSubjectType.ApiKey,
                "member" => ListSpendingLocksSubjectType.Member,
                "team" => ListSpendingLocksSubjectType.Team,
                _ => null,
            };
        }
    }
}