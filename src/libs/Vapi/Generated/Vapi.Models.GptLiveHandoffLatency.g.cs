
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GptLiveHandoffLatency
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.GptLiveHandoffLatencyOutcomeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.GptLiveHandoffLatencyOutcome Outcome { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasonerSteps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vapi.GptLiveReasonerStepLatency> ReasonerSteps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolCalls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vapi.GptLiveToolLatency> ToolCalls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public double? DurationMs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GptLiveHandoffLatency" /> class.
        /// </summary>
        /// <param name="outcome"></param>
        /// <param name="reasonerSteps"></param>
        /// <param name="toolCalls"></param>
        /// <param name="id"></param>
        /// <param name="durationMs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GptLiveHandoffLatency(
            global::Vapi.GptLiveHandoffLatencyOutcome outcome,
            global::System.Collections.Generic.IList<global::Vapi.GptLiveReasonerStepLatency> reasonerSteps,
            global::System.Collections.Generic.IList<global::Vapi.GptLiveToolLatency> toolCalls,
            string id,
            double? durationMs)
        {
            this.Outcome = outcome;
            this.ReasonerSteps = reasonerSteps ?? throw new global::System.ArgumentNullException(nameof(reasonerSteps));
            this.ToolCalls = toolCalls ?? throw new global::System.ArgumentNullException(nameof(toolCalls));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.DurationMs = durationMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GptLiveHandoffLatency" /> class.
        /// </summary>
        public GptLiveHandoffLatency()
        {
        }

    }
}