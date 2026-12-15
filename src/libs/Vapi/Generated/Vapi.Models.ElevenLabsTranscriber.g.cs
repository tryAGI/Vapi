
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ElevenLabsTranscriber
    {
        /// <summary>
        /// This is the transcription provider that will be used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ElevenLabsTranscriberProviderJsonConverter))]
        public global::Vapi.ElevenLabsTranscriberProvider Provider { get; set; }

        /// <summary>
        /// This is the model that will be used for the transcription.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ElevenLabsTranscriberModelJsonConverter))]
        public global::Vapi.ElevenLabsTranscriberModel? Model { get; set; }

        /// <summary>
        /// How ElevenLabs commits transcripts. Defaults to turn_prediction for scribe_v3_live and vad for other models.<br/>
        /// turn_prediction lets ElevenLabs' turn model decide the end of a turn (scribe_v3_live only).<br/>
        /// VAD parameters still apply as a silence fallback with turn_prediction.<br/>
        /// An explicit startSpeakingPlan.smartEndpointingPlan or enabled legacy smartEndpointingEnabled takes precedence over native turn endpointing.<br/>
        /// When native turn endpointing is active, startSpeakingPlan.customEndpointingRules and transcriptionEndpointingPlan delays are bypassed.<br/>
        /// Member/squad overrides inherit the model; if the effective model is not scribe_v3_live, an inherited native strategy is normalized to vad.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitStrategy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ElevenLabsTranscriberCommitStrategyJsonConverter))]
        public global::Vapi.ElevenLabsTranscriberCommitStrategy? CommitStrategy { get; set; }

        /// <summary>
        /// Language for transcription. `multi` enables automatic code-switching on scribe_v3_live.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ElevenLabsTranscriberLanguageJsonConverter))]
        public global::Vapi.ElevenLabsTranscriberLanguage? Language { get; set; }

        /// <summary>
        /// Language detection hints for scribe_v3_live. Duplicates are removed; [] explicitly clears inherited hints.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languages")]
        public global::System.Collections.Generic.IList<global::Vapi.ElevenLabsTranscriberLanguage2>? Languages { get; set; }

        /// <summary>
        /// Words or phrases to bias the transcription towards, such as product names. Supported on scribe_v2 (up to 100 terms of 50 characters each) and scribe_v2_realtime or scribe_v3_live (up to 50 terms of 20 characters each). Each term has at most 5 words and none of `&lt; &gt; { } [ ] \`. Adds ElevenLabs' keyterm prompting rate to the transcriber cost.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keyterms")]
        public global::System.Collections.Generic.IList<string>? Keyterms { get; set; }

        /// <summary>
        /// This is the number of seconds of silence before VAD commits (0.3-3.0).<br/>
        /// Example: 1.5F
        /// </summary>
        /// <example>1.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("silenceThresholdSeconds")]
        public double? SilenceThresholdSeconds { get; set; }

        /// <summary>
        /// This is the VAD sensitivity (0.1-0.9, lower indicates more sensitive).<br/>
        /// Example: 0.4F
        /// </summary>
        /// <example>0.4F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidenceThreshold")]
        public double? ConfidenceThreshold { get; set; }

        /// <summary>
        /// This is the minimum speech duration for VAD (50-2000ms).<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("minSpeechDurationMs")]
        public double? MinSpeechDurationMs { get; set; }

        /// <summary>
        /// This is the minimum silence duration for VAD (50-2000ms).<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("minSilenceDurationMs")]
        public double? MinSilenceDurationMs { get; set; }

        /// <summary>
        /// This is the plan for transcriber provider fallbacks in the event that the primary transcriber provider fails.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallbackPlan")]
        public global::Vapi.FallbackTranscriberPlan? FallbackPlan { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ElevenLabsTranscriber" /> class.
        /// </summary>
        /// <param name="provider">
        /// This is the transcription provider that will be used.
        /// </param>
        /// <param name="model">
        /// This is the model that will be used for the transcription.
        /// </param>
        /// <param name="commitStrategy">
        /// How ElevenLabs commits transcripts. Defaults to turn_prediction for scribe_v3_live and vad for other models.<br/>
        /// turn_prediction lets ElevenLabs' turn model decide the end of a turn (scribe_v3_live only).<br/>
        /// VAD parameters still apply as a silence fallback with turn_prediction.<br/>
        /// An explicit startSpeakingPlan.smartEndpointingPlan or enabled legacy smartEndpointingEnabled takes precedence over native turn endpointing.<br/>
        /// When native turn endpointing is active, startSpeakingPlan.customEndpointingRules and transcriptionEndpointingPlan delays are bypassed.<br/>
        /// Member/squad overrides inherit the model; if the effective model is not scribe_v3_live, an inherited native strategy is normalized to vad.
        /// </param>
        /// <param name="language">
        /// Language for transcription. `multi` enables automatic code-switching on scribe_v3_live.
        /// </param>
        /// <param name="languages">
        /// Language detection hints for scribe_v3_live. Duplicates are removed; [] explicitly clears inherited hints.
        /// </param>
        /// <param name="keyterms">
        /// Words or phrases to bias the transcription towards, such as product names. Supported on scribe_v2 (up to 100 terms of 50 characters each) and scribe_v2_realtime or scribe_v3_live (up to 50 terms of 20 characters each). Each term has at most 5 words and none of `&lt; &gt; { } [ ] \`. Adds ElevenLabs' keyterm prompting rate to the transcriber cost.
        /// </param>
        /// <param name="silenceThresholdSeconds">
        /// This is the number of seconds of silence before VAD commits (0.3-3.0).<br/>
        /// Example: 1.5F
        /// </param>
        /// <param name="confidenceThreshold">
        /// This is the VAD sensitivity (0.1-0.9, lower indicates more sensitive).<br/>
        /// Example: 0.4F
        /// </param>
        /// <param name="minSpeechDurationMs">
        /// This is the minimum speech duration for VAD (50-2000ms).<br/>
        /// Example: 100
        /// </param>
        /// <param name="minSilenceDurationMs">
        /// This is the minimum silence duration for VAD (50-2000ms).<br/>
        /// Example: 100
        /// </param>
        /// <param name="fallbackPlan">
        /// This is the plan for transcriber provider fallbacks in the event that the primary transcriber provider fails.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ElevenLabsTranscriber(
            global::Vapi.ElevenLabsTranscriberProvider provider,
            global::Vapi.ElevenLabsTranscriberModel? model,
            global::Vapi.ElevenLabsTranscriberCommitStrategy? commitStrategy,
            global::Vapi.ElevenLabsTranscriberLanguage? language,
            global::System.Collections.Generic.IList<global::Vapi.ElevenLabsTranscriberLanguage2>? languages,
            global::System.Collections.Generic.IList<string>? keyterms,
            double? silenceThresholdSeconds,
            double? confidenceThreshold,
            double? minSpeechDurationMs,
            double? minSilenceDurationMs,
            global::Vapi.FallbackTranscriberPlan? fallbackPlan)
        {
            this.Provider = provider;
            this.Model = model;
            this.CommitStrategy = commitStrategy;
            this.Language = language;
            this.Languages = languages;
            this.Keyterms = keyterms;
            this.SilenceThresholdSeconds = silenceThresholdSeconds;
            this.ConfidenceThreshold = confidenceThreshold;
            this.MinSpeechDurationMs = minSpeechDurationMs;
            this.MinSilenceDurationMs = minSilenceDurationMs;
            this.FallbackPlan = fallbackPlan;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ElevenLabsTranscriber" /> class.
        /// </summary>
        public ElevenLabsTranscriber()
        {
        }

    }
}