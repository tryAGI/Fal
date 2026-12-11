
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum GetSpendingAlertResponsePeriod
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
    public static class GetSpendingAlertResponsePeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpendingAlertResponsePeriod value)
        {
            return value switch
            {
                GetSpendingAlertResponsePeriod.Daily => "daily",
                GetSpendingAlertResponsePeriod.Monthly => "monthly",
                GetSpendingAlertResponsePeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpendingAlertResponsePeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => GetSpendingAlertResponsePeriod.Daily,
                "monthly" => GetSpendingAlertResponsePeriod.Monthly,
                "weekly" => GetSpendingAlertResponsePeriod.Weekly,
                _ => null,
            };
        }
    }
}