
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProviderFailedDetails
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
        /// The existing call ended reason code for this provider failure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ProviderFailedDetailsReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.ProviderFailedDetailsReason Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderFailedDetails" /> class.
        /// </summary>
        /// <param name="provider">
        /// The voice or transcriber provider.
        /// </param>
        /// <param name="reason">
        /// The existing call ended reason code for this provider failure.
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
        public ProviderFailedDetails(
            string provider,
            global::Vapi.ProviderFailedDetailsReason reason,
            string? voiceId,
            string? model)
        {
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.VoiceId = voiceId;
            this.Model = model;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProviderFailedDetails" /> class.
        /// </summary>
        public ProviderFailedDetails()
        {
        }

    }
}