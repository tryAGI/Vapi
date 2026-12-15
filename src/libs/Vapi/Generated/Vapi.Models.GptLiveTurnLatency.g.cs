
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GptLiveTurnLatency
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("handoffs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vapi.GptLiveHandoffLatency> Handoffs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GptLiveTurnLatency" /> class.
        /// </summary>
        /// <param name="handoffs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GptLiveTurnLatency(
            global::System.Collections.Generic.IList<global::Vapi.GptLiveHandoffLatency> handoffs)
        {
            this.Handoffs = handoffs ?? throw new global::System.ArgumentNullException(nameof(handoffs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GptLiveTurnLatency" /> class.
        /// </summary>
        public GptLiveTurnLatency()
        {
        }

    }
}