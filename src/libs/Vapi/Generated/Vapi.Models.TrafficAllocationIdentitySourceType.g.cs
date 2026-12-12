
#nullable enable

namespace Vapi
{
    /// <summary>
    /// What identifies a caller. 'caller-id' is the caller's phone number, or their SIP username when there is no number. 'sip-header' reads one header of the inbound SIP INVITE, for lines where a contact center or SIP trunk places every call and all calls share one caller ID. A 'sip-header' source applies to inbound phone calls only, and it governs every inbound call to the assistant: one that does not carry the header is never identified by its caller ID instead. It is sent to a version at random each time, and its routing log entry records the miss. Only numbers whose calls arrive over Vapi SIP deliver SIP headers. On a Twilio, Telnyx or Vonage number every inbound call misses, so on an assistant that also answers callers with their own caller IDs, those callers stop staying on one version once a header is named. Outbound and web calls are not affected: an outbound call still stays on one version by the customer it dials. 'variable' reads one of the call's variableValues, such as a member id your integration passes on each call; it is the only source a web call can use, since a web call has no caller ID. A 'variable' source applies to every call, inbound, outbound and web, and a call that does not carry the variable is likewise sent to a version at random with the miss recorded.
    /// </summary>
    public enum TrafficAllocationIdentitySourceType
    {
        /// <summary>
        /// one that does not carry the header is never identified by its caller ID instead. It is sent to a version at random each time, and its routing log entry records the miss. Only numbers whose calls arrive over Vapi SIP deliver SIP headers. On a Twilio, Telnyx or Vonage number every inbound call misses, so on an assistant that also answers callers with their own caller IDs, those callers stop staying on one version once a header is named. Outbound and web calls are not affected: an outbound call still stays on one version by the customer it dials. 'variable' reads one of the call's variableValues, such as a member id your integration passes on each call; it is the only source a web call can use, since a web call has no caller ID. A 'variable' source applies to every call, inbound, outbound and web, and a call that does not carry the variable is likewise sent to a version at random with the miss recorded.
        /// </summary>
        CallerId,
        /// <summary>
        /// one that does not carry the header is never identified by its caller ID instead. It is sent to a version at random each time, and its routing log entry records the miss. Only numbers whose calls arrive over Vapi SIP deliver SIP headers. On a Twilio, Telnyx or Vonage number every inbound call misses, so on an assistant that also answers callers with their own caller IDs, those callers stop staying on one version once a header is named. Outbound and web calls are not affected: an outbound call still stays on one version by the customer it dials. 'variable' reads one of the call's variableValues, such as a member id your integration passes on each call; it is the only source a web call can use, since a web call has no caller ID. A 'variable' source applies to every call, inbound, outbound and web, and a call that does not carry the variable is likewise sent to a version at random with the miss recorded.
        /// </summary>
        SipHeader,
        /// <summary>
        /// one that does not carry the header is never identified by its caller ID instead. It is sent to a version at random each time, and its routing log entry records the miss. Only numbers whose calls arrive over Vapi SIP deliver SIP headers. On a Twilio, Telnyx or Vonage number every inbound call misses, so on an assistant that also answers callers with their own caller IDs, those callers stop staying on one version once a header is named. Outbound and web calls are not affected: an outbound call still stays on one version by the customer it dials. 'variable' reads one of the call's variableValues, such as a member id your integration passes on each call; it is the only source a web call can use, since a web call has no caller ID. A 'variable' source applies to every call, inbound, outbound and web, and a call that does not carry the variable is likewise sent to a version at random with the miss recorded.
        /// </summary>
        Variable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TrafficAllocationIdentitySourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TrafficAllocationIdentitySourceType value)
        {
            return value switch
            {
                TrafficAllocationIdentitySourceType.CallerId => "caller-id",
                TrafficAllocationIdentitySourceType.SipHeader => "sip-header",
                TrafficAllocationIdentitySourceType.Variable => "variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TrafficAllocationIdentitySourceType? ToEnum(string value)
        {
            return value switch
            {
                "caller-id" => TrafficAllocationIdentitySourceType.CallerId,
                "sip-header" => TrafficAllocationIdentitySourceType.SipHeader,
                "variable" => TrafficAllocationIdentitySourceType.Variable,
                _ => null,
            };
        }
    }
}