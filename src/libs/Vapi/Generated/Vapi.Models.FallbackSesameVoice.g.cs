
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FallbackSesameVoice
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.FallbackSesameVoiceProviderJsonConverter))]
        public global::Vapi.FallbackSesameVoiceProvider Provider { get; set; }

        /// <summary>
        /// Use a built-in Sesame voice name or a custom voice UUID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceId")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.AnyOfJsonConverter<global::Vapi.FallbackSesameVoiceVoiceId?, global::System.Guid?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.AnyOf<global::Vapi.FallbackSesameVoiceVoiceId?, global::System.Guid?> VoiceId { get; set; }

        /// <summary>
        /// This is the model that will be used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.FallbackSesameVoiceModelJsonConverter))]
        public global::Vapi.FallbackSesameVoiceModel Model { get; set; }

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
        /// Initializes a new instance of the <see cref="FallbackSesameVoice" /> class.
        /// </summary>
        /// <param name="voiceId">
        /// Use a built-in Sesame voice name or a custom voice UUID.
        /// </param>
        /// <param name="cachingEnabled">
        /// This is the flag to toggle voice caching for the assistant.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="provider">
        /// This is the voice provider that will be used.
        /// </param>
        /// <param name="model">
        /// This is the model that will be used.
        /// </param>
        /// <param name="chunkPlan">
        /// This is the plan for chunking the model output before it is sent to the voice provider.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FallbackSesameVoice(
            global::Vapi.AnyOf<global::Vapi.FallbackSesameVoiceVoiceId?, global::System.Guid?> voiceId,
            bool? cachingEnabled,
            global::Vapi.FallbackSesameVoiceProvider provider,
            global::Vapi.FallbackSesameVoiceModel model,
            global::Vapi.ChunkPlan? chunkPlan)
        {
            this.CachingEnabled = cachingEnabled;
            this.Provider = provider;
            this.VoiceId = voiceId;
            this.Model = model;
            this.ChunkPlan = chunkPlan;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackSesameVoice" /> class.
        /// </summary>
        public FallbackSesameVoice()
        {
        }

    }
}