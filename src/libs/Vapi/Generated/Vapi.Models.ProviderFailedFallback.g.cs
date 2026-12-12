
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderFailedFallback
    {
        /// <summary>
        /// The voice or transcriber provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        /// The voice ID when the voice exposes one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceId")]
        public string? VoiceId { get; set; }

        /// <summary>
        /// The transcriber model when the transcriber exposes one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Whether the customer configured the replacement or Vapi selected it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ProviderFailedFallbackSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.ProviderFailedFallbackSource Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderFailedFallback" /> class.
        /// </summary>
        /// <param name="provider">
        /// The voice or transcriber provider.
        /// </param>
        /// <param name="source">
        /// Whether the customer configured the replacement or Vapi selected it.
        /// </param>
        /// <param name="voiceId">
        /// The voice ID when the voice exposes one.
        /// </param>
        /// <param name="model">
        /// The transcriber model when the transcriber exposes one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProviderFailedFallback(
            string provider,
            global::Vapi.ProviderFailedFallbackSource source,
            string? voiceId,
            string? model)
        {
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.VoiceId = voiceId;
            this.Model = model;
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderFailedFallback" /> class.
        /// </summary>
        public ProviderFailedFallback()
        {
        }

    }
}