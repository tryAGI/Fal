
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum ListOrganizationSpendingAlertsResponseAlertPeriod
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
    public static class ListOrganizationSpendingAlertsResponseAlertPeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListOrganizationSpendingAlertsResponseAlertPeriod value)
        {
            return value switch
            {
                ListOrganizationSpendingAlertsResponseAlertPeriod.Daily => "daily",
                ListOrganizationSpendingAlertsResponseAlertPeriod.Monthly => "monthly",
                ListOrganizationSpendingAlertsResponseAlertPeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListOrganizationSpendingAlertsResponseAlertPeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => ListOrganizationSpendingAlertsResponseAlertPeriod.Daily,
                "monthly" => ListOrganizationSpendingAlertsResponseAlertPeriod.Monthly,
                "weekly" => ListOrganizationSpendingAlertsResponseAlertPeriod.Weekly,
                _ => null,
            };
        }
    }
}