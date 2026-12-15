
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TrafficAllocationIdentitySource
    {
        /// <summary>
        /// What identifies a caller. 'caller-id' is the caller's phone number, or their SIP username when there is no number. 'sip-header' reads one header of the inbound SIP INVITE, for lines where a contact center or SIP trunk places every call and all calls share one caller ID. A 'sip-header' source applies to inbound phone calls only, and it governs every inbound call to the assistant: one that does not carry the header is never identified by its caller ID instead. It is sent to a version at random each time, and its routing log entry records the miss. Only numbers whose calls arrive over Vapi SIP deliver SIP headers. On a Twilio, Telnyx or Vonage number every inbound call misses, so on an assistant that also answers callers with their own caller IDs, those callers stop staying on one version once a header is named. Outbound and web calls are not affected: an outbound call still stays on one version by the customer it dials. 'variable' reads one of the call's variableValues, such as a member id your integration passes on each call; it is the only source a web call can use, since a web call has no caller ID. A 'variable' source applies to every call, inbound, outbound and web, and a call that does not carry the variable is likewise sent to a version at random with the miss recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.TrafficAllocationIdentitySourceTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.TrafficAllocationIdentitySourceType Type { get; set; }

        /// <summary>
        /// The SIP header to read, such as "X-Member-Id", or the variable to read, such as "memberId". Required when type is 'sip-header' or 'variable', and not allowed for 'caller-id'. Header names match without regard to case; variable names match exactly. Values are compared with case and whitespace ignored, so "M-42" and "m 42" are one caller, and a withheld-number value such as "anonymous" counts as missing; send a long numeric id as a string. A call where the value is missing or empty is not sticky: it is sent to a version at random, in the proportions of the split.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficAllocationIdentitySource" /> class.
        /// </summary>
        /// <param name="type">
        /// What identifies a caller. 'caller-id' is the caller's phone number, or their SIP username when there is no number. 'sip-header' reads one header of the inbound SIP INVITE, for lines where a contact center or SIP trunk places every call and all calls share one caller ID. A 'sip-header' source applies to inbound phone calls only, and it governs every inbound call to the assistant: one that does not carry the header is never identified by its caller ID instead. It is sent to a version at random each time, and its routing log entry records the miss. Only numbers whose calls arrive over Vapi SIP deliver SIP headers. On a Twilio, Telnyx or Vonage number every inbound call misses, so on an assistant that also answers callers with their own caller IDs, those callers stop staying on one version once a header is named. Outbound and web calls are not affected: an outbound call still stays on one version by the customer it dials. 'variable' reads one of the call's variableValues, such as a member id your integration passes on each call; it is the only source a web call can use, since a web call has no caller ID. A 'variable' source applies to every call, inbound, outbound and web, and a call that does not carry the variable is likewise sent to a version at random with the miss recorded.
        /// </param>
        /// <param name="name">
        /// The SIP header to read, such as "X-Member-Id", or the variable to read, such as "memberId". Required when type is 'sip-header' or 'variable', and not allowed for 'caller-id'. Header names match without regard to case; variable names match exactly. Values are compared with case and whitespace ignored, so "M-42" and "m 42" are one caller, and a withheld-number value such as "anonymous" counts as missing; send a long numeric id as a string. A call where the value is missing or empty is not sticky: it is sent to a version at random, in the proportions of the split.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TrafficAllocationIdentitySource(
            global::Vapi.TrafficAllocationIdentitySourceType type,
            string? name)
        {
            this.Type = type;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficAllocationIdentitySource" /> class.
        /// </summary>
        public TrafficAllocationIdentitySource()
        {
        }

    }
}