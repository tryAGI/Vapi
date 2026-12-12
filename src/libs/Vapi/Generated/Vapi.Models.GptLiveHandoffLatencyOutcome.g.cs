
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum GptLiveHandoffLatencyOutcome
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Incomplete,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GptLiveHandoffLatencyOutcomeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GptLiveHandoffLatencyOutcome value)
        {
            return value switch
            {
                GptLiveHandoffLatencyOutcome.Cancelled => "cancelled",
                GptLiveHandoffLatencyOutcome.Completed => "completed",
                GptLiveHandoffLatencyOutcome.Error => "error",
                GptLiveHandoffLatencyOutcome.Incomplete => "incomplete",
                GptLiveHandoffLatencyOutcome.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GptLiveHandoffLatencyOutcome? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => GptLiveHandoffLatencyOutcome.Cancelled,
                "completed" => GptLiveHandoffLatencyOutcome.Completed,
                "error" => GptLiveHandoffLatencyOutcome.Error,
                "incomplete" => GptLiveHandoffLatencyOutcome.Incomplete,
                "unknown" => GptLiveHandoffLatencyOutcome.Unknown,
                _ => null,
            };
        }
    }
}