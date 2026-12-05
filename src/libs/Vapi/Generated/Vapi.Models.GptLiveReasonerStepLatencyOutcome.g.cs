
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum GptLiveReasonerStepLatencyOutcome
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
    public static class GptLiveReasonerStepLatencyOutcomeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GptLiveReasonerStepLatencyOutcome value)
        {
            return value switch
            {
                GptLiveReasonerStepLatencyOutcome.Cancelled => "cancelled",
                GptLiveReasonerStepLatencyOutcome.Completed => "completed",
                GptLiveReasonerStepLatencyOutcome.Error => "error",
                GptLiveReasonerStepLatencyOutcome.Incomplete => "incomplete",
                GptLiveReasonerStepLatencyOutcome.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GptLiveReasonerStepLatencyOutcome? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => GptLiveReasonerStepLatencyOutcome.Cancelled,
                "completed" => GptLiveReasonerStepLatencyOutcome.Completed,
                "error" => GptLiveReasonerStepLatencyOutcome.Error,
                "incomplete" => GptLiveReasonerStepLatencyOutcome.Incomplete,
                "unknown" => GptLiveReasonerStepLatencyOutcome.Unknown,
                _ => null,
            };
        }
    }
}