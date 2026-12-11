
#nullable enable

namespace Fal
{
    /// <summary>
    /// Window the threshold applies to, in UTC<br/>
    /// Example: monthly
    /// </summary>
    public enum CreateOrganizationSpendingAlertResponsePeriod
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
    public static class CreateOrganizationSpendingAlertResponsePeriodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateOrganizationSpendingAlertResponsePeriod value)
        {
            return value switch
            {
                CreateOrganizationSpendingAlertResponsePeriod.Daily => "daily",
                CreateOrganizationSpendingAlertResponsePeriod.Monthly => "monthly",
                CreateOrganizationSpendingAlertResponsePeriod.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateOrganizationSpendingAlertResponsePeriod? ToEnum(string value)
        {
            return value switch
            {
                "daily" => CreateOrganizationSpendingAlertResponsePeriod.Daily,
                "monthly" => CreateOrganizationSpendingAlertResponsePeriod.Monthly,
                "weekly" => CreateOrganizationSpendingAlertResponsePeriod.Weekly,
                _ => null,
            };
        }
    }
}