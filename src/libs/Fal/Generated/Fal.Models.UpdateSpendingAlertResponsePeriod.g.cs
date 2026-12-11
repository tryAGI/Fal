
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum UpdateSpendingAlertResponsePeriod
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
    public static class UpdateSpendingAlertResponsePeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateSpendingAlertResponsePeriod value)
        {
            return value switch
            {
                UpdateSpendingAlertResponsePeriod.Daily => "daily",
                UpdateSpendingAlertResponsePeriod.Monthly => "monthly",
                UpdateSpendingAlertResponsePeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateSpendingAlertResponsePeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => UpdateSpendingAlertResponsePeriod.Daily,
                "monthly" => UpdateSpendingAlertResponsePeriod.Monthly,
                "weekly" => UpdateSpendingAlertResponsePeriod.Weekly,
                _ => null,
            };
        }
    }
}