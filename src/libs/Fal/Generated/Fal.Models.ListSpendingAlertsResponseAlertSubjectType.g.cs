
#nullable enable

namespace Fal
{
    /// <summary>
    /// What the control applies to: `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).<br/>
    /// Example: api_key
    /// </summary>
    public enum ListSpendingAlertsResponseAlertSubjectType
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
    public static class ListSpendingAlertsResponseAlertSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSpendingAlertsResponseAlertSubjectType value)
        {
            return value switch
            {
                ListSpendingAlertsResponseAlertSubjectType.ApiKey => "api_key",
                ListSpendingAlertsResponseAlertSubjectType.Member => "member",
                ListSpendingAlertsResponseAlertSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSpendingAlertsResponseAlertSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => ListSpendingAlertsResponseAlertSubjectType.ApiKey,
                "member" => ListSpendingAlertsResponseAlertSubjectType.Member,
                "team" => ListSpendingAlertsResponseAlertSubjectType.Team,
                _ => null,
            };
        }
    }
}