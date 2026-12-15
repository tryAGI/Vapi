
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PerformanceMetrics
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gptLive")]
        public global::Vapi.GptLiveLatencyMetrics? GptLive { get; set; }

        /// <summary>
        /// These are the individual latencies for each turn, in milliseconds, measured on Vapi's servers without network or playback time.<br/>
        /// A turn is recorded only when the assistant replies to the user. A first message the assistant speaks first is not recorded; with `assistant-waits-for-user` it is recorded, with `endpointingLatency` 0. A component that was not measured on a turn is 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turnLatencies")]
        public global::System.Collections.Generic.IList<global::Vapi.TurnLatency>? TurnLatencies { get; set; }

        /// <summary>
        /// This is the average `modelLatency` across `turnLatencies`, in milliseconds.<br/>
        /// Turns that recorded 0 because the model latency was not measured are included in the average.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelLatencyAverage")]
        public double? ModelLatencyAverage { get; set; }

        /// <summary>
        /// This is the average `voiceLatency` across `turnLatencies`, in milliseconds.<br/>
        /// Turns that recorded 0 because the voice latency was not measured are included in the average.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceLatencyAverage")]
        public double? VoiceLatencyAverage { get; set; }

        /// <summary>
        /// This is the average latency for the transcriber.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcriberLatencyAverage")]
        public double? TranscriberLatencyAverage { get; set; }

        /// <summary>
        /// This is the average latency for the endpointing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpointingLatencyAverage")]
        public double? EndpointingLatencyAverage { get; set; }

        /// <summary>
        /// This is the average latency for complete turns.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turnLatencyAverage")]
        public double? TurnLatencyAverage { get; set; }

        /// <summary>
        /// This is the average latency for packets received from the transport provider in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fromTransportLatencyAverage")]
        public double? FromTransportLatencyAverage { get; set; }

        /// <summary>
        /// This is the average latency for packets sent to the transport provider in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toTransportLatencyAverage")]
        public double? ToTransportLatencyAverage { get; set; }

        /// <summary>
        /// This is the number of times the user was interrupted by the assistant during the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("numUserInterrupted")]
        public double? NumUserInterrupted { get; set; }

        /// <summary>
        /// This is the number of times the assistant was interrupted by the user during the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("numAssistantInterrupted")]
        public double? NumAssistantInterrupted { get; set; }

        /// <summary>
        /// This is `true` when the call was recorded with `TurnLatency.unmeasured`, so a turn without that list had every component measured.<br/>
        /// Absent on calls recorded before `unmeasured` existed, where a 0 latency may mean either 0ms or "not measured".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turnLatencyUnmeasuredTracked")]
        public bool? TurnLatencyUnmeasuredTracked { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerformanceMetrics" /> class.
        /// </summary>
        /// <param name="gptLive"></param>
        /// <param name="turnLatencies">
        /// These are the individual latencies for each turn, in milliseconds, measured on Vapi's servers without network or playback time.<br/>
        /// A turn is recorded only when the assistant replies to the user. A first message the assistant speaks first is not recorded; with `assistant-waits-for-user` it is recorded, with `endpointingLatency` 0. A component that was not measured on a turn is 0.
        /// </param>
        /// <param name="modelLatencyAverage">
        /// This is the average `modelLatency` across `turnLatencies`, in milliseconds.<br/>
        /// Turns that recorded 0 because the model latency was not measured are included in the average.
        /// </param>
        /// <param name="voiceLatencyAverage">
        /// This is the average `voiceLatency` across `turnLatencies`, in milliseconds.<br/>
        /// Turns that recorded 0 because the voice latency was not measured are included in the average.
        /// </param>
        /// <param name="transcriberLatencyAverage">
        /// This is the average latency for the transcriber.
        /// </param>
        /// <param name="endpointingLatencyAverage">
        /// This is the average latency for the endpointing.
        /// </param>
        /// <param name="turnLatencyAverage">
        /// This is the average latency for complete turns.
        /// </param>
        /// <param name="fromTransportLatencyAverage">
        /// This is the average latency for packets received from the transport provider in milliseconds.
        /// </param>
        /// <param name="toTransportLatencyAverage">
        /// This is the average latency for packets sent to the transport provider in milliseconds.
        /// </param>
        /// <param name="numUserInterrupted">
        /// This is the number of times the user was interrupted by the assistant during the call.
        /// </param>
        /// <param name="numAssistantInterrupted">
        /// This is the number of times the assistant was interrupted by the user during the call.
        /// </param>
        /// <param name="turnLatencyUnmeasuredTracked">
        /// This is `true` when the call was recorded with `TurnLatency.unmeasured`, so a turn without that list had every component measured.<br/>
        /// Absent on calls recorded before `unmeasured` existed, where a 0 latency may mean either 0ms or "not measured".
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerformanceMetrics(
            global::Vapi.GptLiveLatencyMetrics? gptLive,
            global::System.Collections.Generic.IList<global::Vapi.TurnLatency>? turnLatencies,
            double? modelLatencyAverage,
            double? voiceLatencyAverage,
            double? transcriberLatencyAverage,
            double? endpointingLatencyAverage,
            double? turnLatencyAverage,
            double? fromTransportLatencyAverage,
            double? toTransportLatencyAverage,
            double? numUserInterrupted,
            double? numAssistantInterrupted,
            bool? turnLatencyUnmeasuredTracked)
        {
            this.GptLive = gptLive;
            this.TurnLatencies = turnLatencies;
            this.ModelLatencyAverage = modelLatencyAverage;
            this.VoiceLatencyAverage = voiceLatencyAverage;
            this.TranscriberLatencyAverage = transcriberLatencyAverage;
            this.EndpointingLatencyAverage = endpointingLatencyAverage;
            this.TurnLatencyAverage = turnLatencyAverage;
            this.FromTransportLatencyAverage = fromTransportLatencyAverage;
            this.ToTransportLatencyAverage = toTransportLatencyAverage;
            this.NumUserInterrupted = numUserInterrupted;
            this.NumAssistantInterrupted = numAssistantInterrupted;
            this.TurnLatencyUnmeasuredTracked = turnLatencyUnmeasuredTracked;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerformanceMetrics" /> class.
        /// </summary>
        public PerformanceMetrics()
        {
        }

    }
}