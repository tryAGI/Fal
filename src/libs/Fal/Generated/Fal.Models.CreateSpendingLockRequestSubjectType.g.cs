
#nullable enable

namespace Fal
{
    /// <summary>
    /// What the control applies to: `team` covers all spend on the team, `api_key` one API key. Controls on a member are made in the dashboard.<br/>
    /// Example: api_key
    /// </summary>
    public enum CreateSpendingLockRequestSubjectType
    {
        /// <summary>
        /// `team` covers all spend on the team, `api_key` one API key. Controls on a member are made in the dashboard.
        /// </summary>
        ApiKey,
        /// <summary>
        /// `team` covers all spend on the team, `api_key` one API key. Controls on a member are made in the dashboard.
        /// </summary>
        Team,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateSpendingLockRequestSubjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendingLockRequestSubjectType value)
        {
            return value switch
            {
                CreateSpendingLockRequestSubjectType.ApiKey => "api_key",
                CreateSpendingLockRequestSubjectType.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendingLockRequestSubjectType? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => CreateSpendingLockRequestSubjectType.ApiKey,
                "team" => CreateSpendingLockRequestSubjectType.Team,
                _ => null,
            };
        }
    }
}