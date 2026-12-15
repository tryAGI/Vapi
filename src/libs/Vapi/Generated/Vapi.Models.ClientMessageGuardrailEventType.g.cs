
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is the type of the message. "guardrail-event" is sent when an assistant's guardrails activate and each time a checked reply reaches its outcome or its recovery action's outcome changes. Client-only and opt-in.
    /// </summary>
    public enum ClientMessageGuardrailEventType
    {
        /// <summary>
        ///
        /// </summary>
        GuardrailEvent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ClientMessageGuardrailEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClientMessageGuardrailEventType value)
        {
            return value switch
            {
                ClientMessageGuardrailEventType.GuardrailEvent => "guardrail-event",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClientMessageGuardrailEventType? ToEnum(string value)
        {
            return value switch
            {
                "guardrail-event" => ClientMessageGuardrailEventType.GuardrailEvent,
                _ => null,
            };
        }
    }
}