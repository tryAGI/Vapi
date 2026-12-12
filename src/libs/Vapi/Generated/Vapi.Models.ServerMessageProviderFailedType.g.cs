
#nullable enable

namespace Vapi
{
    /// <summary>
    /// Opt in through assistant.serverMessages to receive provider failures during calls.
    /// </summary>
    public enum ServerMessageProviderFailedType
    {
        /// <summary>
        ///
        /// </summary>
        ProviderFailed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServerMessageProviderFailedTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServerMessageProviderFailedType value)
        {
            return value switch
            {
                ServerMessageProviderFailedType.ProviderFailed => "provider.failed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServerMessageProviderFailedType? ToEnum(string value)
        {
            return value switch
            {
                "provider.failed" => ServerMessageProviderFailedType.ProviderFailed,
                _ => null,
            };
        }
    }
}