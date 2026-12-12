
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum PhonicModelProvider
    {
        /// <summary>
        ///
        /// </summary>
        Phonic,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PhonicModelProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PhonicModelProvider value)
        {
            return value switch
            {
                PhonicModelProvider.Phonic => "phonic",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PhonicModelProvider? ToEnum(string value)
        {
            return value switch
            {
                "phonic" => PhonicModelProvider.Phonic,
                _ => null,
            };
        }
    }
}