
#nullable enable

namespace Vapi
{
    /// <summary>
    /// How ElevenLabs commits transcripts. Defaults to turn_prediction for scribe_v3_live and vad for other models.<br/>
    /// turn_prediction lets ElevenLabs' turn model decide the end of a turn (scribe_v3_live only).<br/>
    /// VAD parameters still apply as a silence fallback with turn_prediction.<br/>
    /// An explicit startSpeakingPlan.smartEndpointingPlan or enabled legacy smartEndpointingEnabled takes precedence over native turn endpointing.<br/>
    /// When native turn endpointing is active, startSpeakingPlan.customEndpointingRules and transcriptionEndpointingPlan delays are bypassed.<br/>
    /// Member/squad overrides inherit the model; if the effective model is not scribe_v3_live, an inherited native strategy is normalized to vad.
    /// </summary>
    public enum FallbackElevenLabsTranscriberCommitStrategy
    {
        /// <summary>
        ///
        /// </summary>
        TurnPrediction,
        /// <summary>
        ///
        /// </summary>
        Vad,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FallbackElevenLabsTranscriberCommitStrategyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FallbackElevenLabsTranscriberCommitStrategy value)
        {
            return value switch
            {
                FallbackElevenLabsTranscriberCommitStrategy.TurnPrediction => "turn_prediction",
                FallbackElevenLabsTranscriberCommitStrategy.Vad => "vad",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FallbackElevenLabsTranscriberCommitStrategy? ToEnum(string value)
        {
            return value switch
            {
                "turn_prediction" => FallbackElevenLabsTranscriberCommitStrategy.TurnPrediction,
                "vad" => FallbackElevenLabsTranscriberCommitStrategy.Vad,
                _ => null,
            };
        }
    }
}