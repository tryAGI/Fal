
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum UpdateOrganizationSpendingAlertResponsePeriod
    {
        /// <summary>
        ///
        /// </summary>
        Daily,
        /// <summary>
        ///
        /// </summary>
        Monthly,
        /// <summary>
        ///
        /// </summary>
        Weekly,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateOrganizationSpendingAlertResponsePeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateOrganizationSpendingAlertResponsePeriod value)
        {
            return value switch
            {
                UpdateOrganizationSpendingAlertResponsePeriod.Daily => "daily",
                UpdateOrganizationSpendingAlertResponsePeriod.Monthly => "monthly",
                UpdateOrganizationSpendingAlertResponsePeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateOrganizationSpendingAlertResponsePeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => UpdateOrganizationSpendingAlertResponsePeriod.Daily,
                "monthly" => UpdateOrganizationSpendingAlertResponsePeriod.Monthly,
                "weekly" => UpdateOrganizationSpendingAlertResponsePeriod.Weekly,
                _ => null,
            };
        }
    }
}