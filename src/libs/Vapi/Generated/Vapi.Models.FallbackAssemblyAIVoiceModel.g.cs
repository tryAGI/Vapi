
#nullable enable

namespace Vapi
{
    /// <summary>
    /// Default Value: assemblyai-tts-1
    /// </summary>
    public enum FallbackAssemblyAIVoiceModel
    {
        /// <summary>
        ///
        /// </summary>
        AssemblyaiTts1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FallbackAssemblyAIVoiceModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FallbackAssemblyAIVoiceModel value)
        {
            return value switch
            {
                FallbackAssemblyAIVoiceModel.AssemblyaiTts1 => "assemblyai-tts-1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FallbackAssemblyAIVoiceModel? ToEnum(string value)
        {
            return value switch
            {
                "assemblyai-tts-1" => FallbackAssemblyAIVoiceModel.AssemblyaiTts1,
                _ => null,
            };
        }
    }
}