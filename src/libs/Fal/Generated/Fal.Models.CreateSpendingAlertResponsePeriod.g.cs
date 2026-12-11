
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum CreateSpendingAlertResponsePeriod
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
    public static class CreateSpendingAlertResponsePeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendingAlertResponsePeriod value)
        {
            return value switch
            {
                CreateSpendingAlertResponsePeriod.Daily => "daily",
                CreateSpendingAlertResponsePeriod.Monthly => "monthly",
                CreateSpendingAlertResponsePeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendingAlertResponsePeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => CreateSpendingAlertResponsePeriod.Daily,
                "monthly" => CreateSpendingAlertResponsePeriod.Monthly,
                "weekly" => CreateSpendingAlertResponsePeriod.Weekly,
                _ => null,
            };
        }
    }
}