
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum AssemblyAIVoiceProvider
    {
        /// <summary>
        ///
        /// </summary>
        AssemblyAi,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AssemblyAIVoiceProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AssemblyAIVoiceProvider value)
        {
            return value switch
            {
                AssemblyAIVoiceProvider.AssemblyAi => "assembly-ai",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AssemblyAIVoiceProvider? ToEnum(string value)
        {
            return value switch
            {
                "assembly-ai" => AssemblyAIVoiceProvider.AssemblyAi,
                _ => null,
            };
        }
    }
}