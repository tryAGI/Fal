
#nullable enable

namespace Fal
{
    /// <summary>
    /// What the control applies to: `team` covers all spend on the team, `api_key` one API key, and `member` requests a team member makes while signed in (not their API keys).<br/>
    /// Example: api_key
    /// </summary>
    public enum CreateOrganizationSpendingLockResponseSubjectType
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
    public static class CreateOrganizationSpendingLockResponseSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateOrganizationSpendingLockResponseSubjectType value)
        {
            return value switch
            {
                CreateOrganizationSpendingLockResponseSubjectType.ApiKey => "api_key",
                CreateOrganizationSpendingLockResponseSubjectType.Member => "member",
                CreateOrganizationSpendingLockResponseSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateOrganizationSpendingLockResponseSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => CreateOrganizationSpendingLockResponseSubjectType.ApiKey,
                "member" => CreateOrganizationSpendingLockResponseSubjectType.Member,
                "team" => CreateOrganizationSpendingLockResponseSubjectType.Team,
                _ => null,
            };
        }
    }
}