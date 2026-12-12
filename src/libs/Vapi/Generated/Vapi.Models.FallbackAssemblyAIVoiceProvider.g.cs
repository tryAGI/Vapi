
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum FallbackAssemblyAIVoiceProvider
    {
        /// <summary>
        ///
        /// </summary>
        AssemblyAi,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FallbackAssemblyAIVoiceProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FallbackAssemblyAIVoiceProvider value)
        {
            return value switch
            {
                FallbackAssemblyAIVoiceProvider.AssemblyAi => "assembly-ai",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FallbackAssemblyAIVoiceProvider? ToEnum(string value)
        {
            return value switch
            {
                "assembly-ai" => FallbackAssemblyAIVoiceProvider.AssemblyAi,
                _ => null,
            };
        }
    }
}