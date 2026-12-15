
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is the type of backoff plan to use. Defaults to fixed.<br/>
    /// @default fixed<br/>
    /// Example: fixed
    /// </summary>
    public enum BackoffPlanType
    {
        /// <summary>
        ///
        /// </summary>
        Exponential,
        /// <summary>
        ///
        /// </summary>
        Fixed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BackoffPlanTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BackoffPlanType value)
        {
            return value switch
            {
                BackoffPlanType.Exponential => "exponential",
                BackoffPlanType.Fixed => "fixed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BackoffPlanType? ToEnum(string value)
        {
            return value switch
            {
                "exponential" => BackoffPlanType.Exponential,
                "fixed" => BackoffPlanType.Fixed,
                _ => null,
            };
        }
    }
}