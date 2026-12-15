
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FallbackVapiVoice
    {
        /// <summary>
        /// This is the flag to toggle voice caching for the assistant.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cachingEnabled")]
        public bool? CachingEnabled { get; set; }

        /// <summary>
        /// This is the voice provider that will be used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.FallbackVapiVoiceProviderJsonConverter))]
        public global::Vapi.FallbackVapiVoiceProvider Provider { get; set; }

        /// <summary>
        /// The voice to use: a built-in Vapi voice name, or a cloned voice ID with version 2 or latest.<br/>
        /// Example: Clara
        /// </summary>
        /// <example>Clara</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceId")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.AnyOfJsonConverter<global::Vapi.FallbackVapiVoiceVoiceId?, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.AnyOf<global::Vapi.FallbackVapiVoiceVoiceId?, string> VoiceId { get; set; }

        /// <summary>
        /// The Vapi voice routing generation. `latest` auto-updates to the newest generation; version 1 uses legacy mappings; version 2 can use xAI-backed voices when available. When omitted, Version 1 is used. Accepts the string channel ('latest', '1', '2'); legacy numeric values (1, 2) are also accepted and coerced to their string form.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.FallbackVapiVoiceVersion2?, double?>))]
        public global::Vapi.OneOf<global::Vapi.FallbackVapiVoiceVersion2?, double?>? Version { get; set; }

        /// <summary>
        /// This is the speed multiplier that will be used.<br/>
        /// @default 1<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// Language for Vapi voice synthesis. For Version 2, omit this field or set `auto` for automatic language detection. Version 1 supports legacy Vapi language values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.FallbackVapiVoiceLanguageJsonConverter))]
        public global::Vapi.FallbackVapiVoiceLanguage? Language { get; set; }

        /// <summary>
        /// List of pronunciation dictionary locators for custom word pronunciations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciationDictionary")]
        public global::System.Collections.Generic.IList<global::Vapi.VapiPronunciationDictionaryLocator>? PronunciationDictionary { get; set; }

        /// <summary>
        /// This is the plan for chunking the model output before it is sent to the voice provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chunkPlan")]
        public global::Vapi.ChunkPlan? ChunkPlan { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackVapiVoice" /> class.
        /// </summary>
        /// <param name="voiceId">
        /// The voice to use: a built-in Vapi voice name, or a cloned voice ID with version 2 or latest.<br/>
        /// Example: Clara
        /// </param>
        /// <param name="cachingEnabled">
        /// This is the flag to toggle voice caching for the assistant.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="provider">
        /// This is the voice provider that will be used.
        /// </param>
        /// <param name="version">
        /// The Vapi voice routing generation. `latest` auto-updates to the newest generation; version 1 uses legacy mappings; version 2 can use xAI-backed voices when available. When omitted, Version 1 is used. Accepts the string channel ('latest', '1', '2'); legacy numeric values (1, 2) are also accepted and coerced to their string form.
        /// </param>
        /// <param name="speed">
        /// This is the speed multiplier that will be used.<br/>
        /// @default 1<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="language">
        /// Language for Vapi voice synthesis. For Version 2, omit this field or set `auto` for automatic language detection. Version 1 supports legacy Vapi language values.
        /// </param>
        /// <param name="pronunciationDictionary">
        /// List of pronunciation dictionary locators for custom word pronunciations.
        /// </param>
        /// <param name="chunkPlan">
        /// This is the plan for chunking the model output before it is sent to the voice provider.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FallbackVapiVoice(
            global::Vapi.AnyOf<global::Vapi.FallbackVapiVoiceVoiceId?, string> voiceId,
            bool? cachingEnabled,
            global::Vapi.FallbackVapiVoiceProvider provider,
            global::Vapi.OneOf<global::Vapi.FallbackVapiVoiceVersion2?, double?>? version,
            double? speed,
            global::Vapi.FallbackVapiVoiceLanguage? language,
            global::System.Collections.Generic.IList<global::Vapi.VapiPronunciationDictionaryLocator>? pronunciationDictionary,
            global::Vapi.ChunkPlan? chunkPlan)
        {
            this.CachingEnabled = cachingEnabled;
            this.Provider = provider;
            this.VoiceId = voiceId;
            this.Version = version;
            this.Speed = speed;
            this.Language = language;
            this.PronunciationDictionary = pronunciationDictionary;
            this.ChunkPlan = chunkPlan;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackVapiVoice" /> class.
        /// </summary>
        public FallbackVapiVoice()
        {
        }

    }
}