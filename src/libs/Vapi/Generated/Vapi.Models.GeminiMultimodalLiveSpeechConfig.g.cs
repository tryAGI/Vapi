
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GeminiMultimodalLiveSpeechConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languageCode")]
        public string? LanguageCode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceConfig")]
        public global::Vapi.GeminiMultimodalLiveVoiceConfig? VoiceConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GeminiMultimodalLiveSpeechConfig" /> class.
        /// </summary>
        /// <param name="languageCode"></param>
        /// <param name="voiceConfig"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GeminiMultimodalLiveSpeechConfig(
            string? languageCode,
            global::Vapi.GeminiMultimodalLiveVoiceConfig? voiceConfig)
        {
            this.LanguageCode = languageCode;
            this.VoiceConfig = voiceConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GeminiMultimodalLiveSpeechConfig" /> class.
        /// </summary>
        public GeminiMultimodalLiveSpeechConfig()
        {
        }

    }
}