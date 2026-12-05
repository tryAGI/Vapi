
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GptLiveLatencyMetrics
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unmatchedHandoffs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vapi.GptLiveHandoffLatency> UnmatchedHandoffs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("handoffLatencyAverage")]
        public double? HandoffLatencyAverage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasonerStepLatencyAverage")]
        public double? ReasonerStepLatencyAverage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolLatencyAverage")]
        public double? ToolLatencyAverage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GptLiveLatencyMetrics" /> class.
        /// </summary>
        /// <param name="unmatchedHandoffs"></param>
        /// <param name="handoffLatencyAverage"></param>
        /// <param name="reasonerStepLatencyAverage"></param>
        /// <param name="toolLatencyAverage"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GptLiveLatencyMetrics(
            global::System.Collections.Generic.IList<global::Vapi.GptLiveHandoffLatency> unmatchedHandoffs,
            double? handoffLatencyAverage,
            double? reasonerStepLatencyAverage,
            double? toolLatencyAverage)
        {
            this.UnmatchedHandoffs = unmatchedHandoffs ?? throw new global::System.ArgumentNullException(nameof(unmatchedHandoffs));
            this.HandoffLatencyAverage = handoffLatencyAverage;
            this.ReasonerStepLatencyAverage = reasonerStepLatencyAverage;
            this.ToolLatencyAverage = toolLatencyAverage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GptLiveLatencyMetrics" /> class.
        /// </summary>
        public GptLiveLatencyMetrics()
        {
        }

    }
}