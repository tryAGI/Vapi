
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum GptLiveToolLatencyOutcome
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
    public static class GptLiveToolLatencyOutcomeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GptLiveToolLatencyOutcome value)
        {
            return value switch
            {
                GptLiveToolLatencyOutcome.Cancelled => "cancelled",
                GptLiveToolLatencyOutcome.Completed => "completed",
                GptLiveToolLatencyOutcome.Error => "error",
                GptLiveToolLatencyOutcome.Incomplete => "incomplete",
                GptLiveToolLatencyOutcome.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GptLiveToolLatencyOutcome? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => GptLiveToolLatencyOutcome.Cancelled,
                "completed" => GptLiveToolLatencyOutcome.Completed,
                "error" => GptLiveToolLatencyOutcome.Error,
                "incomplete" => GptLiveToolLatencyOutcome.Incomplete,
                "unknown" => GptLiveToolLatencyOutcome.Unknown,
                _ => null,
            };
        }
    }
}