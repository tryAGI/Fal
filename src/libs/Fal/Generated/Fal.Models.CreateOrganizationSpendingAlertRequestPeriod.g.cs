
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum CreateOrganizationSpendingAlertRequestPeriod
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
    public static class CreateOrganizationSpendingAlertRequestPeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateOrganizationSpendingAlertRequestPeriod value)
        {
            return value switch
            {
                CreateOrganizationSpendingAlertRequestPeriod.Daily => "daily",
                CreateOrganizationSpendingAlertRequestPeriod.Monthly => "monthly",
                CreateOrganizationSpendingAlertRequestPeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateOrganizationSpendingAlertRequestPeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => CreateOrganizationSpendingAlertRequestPeriod.Daily,
                "monthly" => CreateOrganizationSpendingAlertRequestPeriod.Monthly,
                "weekly" => CreateOrganizationSpendingAlertRequestPeriod.Weekly,
                _ => null,
            };
        }
    }
}