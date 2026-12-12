
#nullable enable

namespace Vapi
{
    /// <summary>
    /// The component that encountered the provider failure.
    /// </summary>
    public enum ServerMessageProviderFailedComponent
    {
        /// <summary>
        ///
        /// </summary>
        Transcriber,
        /// <summary>
        ///
        /// </summary>
        Voice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServerMessageProviderFailedComponentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServerMessageProviderFailedComponent value)
        {
            return value switch
            {
                ServerMessageProviderFailedComponent.Transcriber => "transcriber",
                ServerMessageProviderFailedComponent.Voice => "voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServerMessageProviderFailedComponent? ToEnum(string value)
        {
            return value switch
            {
                "transcriber" => ServerMessageProviderFailedComponent.Transcriber,
                "voice" => ServerMessageProviderFailedComponent.Voice,
                _ => null,
            };
        }
    }
}