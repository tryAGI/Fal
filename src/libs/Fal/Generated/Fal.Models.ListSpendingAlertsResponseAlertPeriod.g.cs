
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum ListSpendingAlertsResponseAlertPeriod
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
    public static class ListSpendingAlertsResponseAlertPeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSpendingAlertsResponseAlertPeriod value)
        {
            return value switch
            {
                ListSpendingAlertsResponseAlertPeriod.Daily => "daily",
                ListSpendingAlertsResponseAlertPeriod.Monthly => "monthly",
                ListSpendingAlertsResponseAlertPeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSpendingAlertsResponseAlertPeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => ListSpendingAlertsResponseAlertPeriod.Daily,
                "monthly" => ListSpendingAlertsResponseAlertPeriod.Monthly,
                "weekly" => ListSpendingAlertsResponseAlertPeriod.Weekly,
                _ => null,
            };
        }
    }
}