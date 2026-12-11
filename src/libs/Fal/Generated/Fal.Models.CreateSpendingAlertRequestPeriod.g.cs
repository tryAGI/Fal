
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum CreateSpendingAlertRequestPeriod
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
    public static class CreateSpendingAlertRequestPeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendingAlertRequestPeriod value)
        {
            return value switch
            {
                CreateSpendingAlertRequestPeriod.Daily => "daily",
                CreateSpendingAlertRequestPeriod.Monthly => "monthly",
                CreateSpendingAlertRequestPeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendingAlertRequestPeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => CreateSpendingAlertRequestPeriod.Daily,
                "monthly" => CreateSpendingAlertRequestPeriod.Monthly,
                "weekly" => CreateSpendingAlertRequestPeriod.Weekly,
                _ => null,
            };
        }
    }
}