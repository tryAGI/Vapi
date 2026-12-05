
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GptLiveReasonerStepLatency
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.GptLiveReasonerStepLatencyOutcomeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.GptLiveReasonerStepLatencyOutcome Outcome { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("round")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Round { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Attempt { get; set; }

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
        /// Initializes a new instance of the <see cref="GptLiveReasonerStepLatency" /> class.
        /// </summary>
        /// <param name="outcome"></param>
        /// <param name="round"></param>
        /// <param name="attempt"></param>
        /// <param name="durationMs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GptLiveReasonerStepLatency(
            global::Vapi.GptLiveReasonerStepLatencyOutcome outcome,
            double round,
            double attempt,
            double? durationMs)
        {
            this.Outcome = outcome;
            this.Round = round;
            this.Attempt = attempt;
            this.DurationMs = durationMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GptLiveReasonerStepLatency" /> class.
        /// </summary>
        public GptLiveReasonerStepLatency()
        {
        }

    }
}