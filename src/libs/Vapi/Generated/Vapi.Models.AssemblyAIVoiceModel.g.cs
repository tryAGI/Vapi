
#nullable enable

namespace Vapi
{
    /// <summary>
    /// Default Value: assemblyai-tts-1
    /// </summary>
    public enum AssemblyAIVoiceModel
    {
        /// <summary>
        ///
        /// </summary>
        AssemblyaiTts1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AssemblyAIVoiceModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AssemblyAIVoiceModel value)
        {
            return value switch
            {
                AssemblyAIVoiceModel.AssemblyaiTts1 => "assemblyai-tts-1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AssemblyAIVoiceModel? ToEnum(string value)
        {
            return value switch
            {
                "assemblyai-tts-1" => AssemblyAIVoiceModel.AssemblyaiTts1,
                _ => null,
            };
        }
    }
}