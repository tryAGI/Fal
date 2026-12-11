
#nullable enable

namespace Fal
{
    /// <summary>
    /// Only return locks that block spend now (`true`), or ones that don't (`false`): lifted, expired, or not yet started<br/>
    /// Example: true
    /// </summary>
    public enum ListSpendingLocksIsActive
    {
        /// <summary>
        /// lifted, expired, or not yet started
        /// </summary>
        False,
        /// <summary>
        /// lifted, expired, or not yet started
        /// </summary>
        True,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListSpendingLocksIsActiveExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSpendingLocksIsActive value)
        {
            return value switch
            {
                ListSpendingLocksIsActive.False => "false",
                ListSpendingLocksIsActive.True => "true",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSpendingLocksIsActive? ToEnum(string value)
        {
            return value switch
            {
                "false" => ListSpendingLocksIsActive.False,
                "true" => ListSpendingLocksIsActive.True,
                _ => null,
            };
        }
    }
}