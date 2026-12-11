
#nullable enable

namespace Fal
{
    /// <summary>
    /// What the control applies to: `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).<br/>
    /// Example: api_key
    /// </summary>
    public enum CreateSpendingAlertResponseSubjectType
    {
        /// <summary>
        /// `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).
        /// </summary>
        ApiKey,
        /// <summary>
        /// `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).
        /// </summary>
        Member,
        /// <summary>
        /// `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).
        /// </summary>
        Team,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateSpendingAlertResponseSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendingAlertResponseSubjectType value)
        {
            return value switch
            {
                CreateSpendingAlertResponseSubjectType.ApiKey => "api_key",
                CreateSpendingAlertResponseSubjectType.Member => "member",
                CreateSpendingAlertResponseSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendingAlertResponseSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => CreateSpendingAlertResponseSubjectType.ApiKey,
                "member" => CreateSpendingAlertResponseSubjectType.Member,
                "team" => CreateSpendingAlertResponseSubjectType.Team,
                _ => null,
            };
        }
    }
}