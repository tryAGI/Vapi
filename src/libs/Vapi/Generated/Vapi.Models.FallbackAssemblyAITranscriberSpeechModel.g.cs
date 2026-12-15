
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is the speech model used for the streaming session.<br/>
    /// Keyterms prompting is supported on universal-streaming-english, the Universal Pro models, and both AssemblyAI STT 3.7 models.<br/>
    /// assemblyai-stt-3-7-realtime-agent is optimized for voice agents; assemblyai-stt-3-7-realtime is optimized for general real-time transcription.<br/>
    /// @default 'universal-streaming-english'
    /// </summary>
    public enum FallbackAssemblyAITranscriberSpeechModel
    {
        /// <summary>
        ///
        /// </summary>
        AssemblyaiStt37Realtime,
        /// <summary>
        ///
        /// </summary>
        AssemblyaiStt37RealtimeAgent,
        /// <summary>
        ///
        /// </summary>
        Universal35Pro,
        /// <summary>
        ///
        /// </summary>
        Universal36Pro,
        /// <summary>
        ///
        /// </summary>
        UniversalStreamingEnglish,
        /// <summary>
        ///
        /// </summary>
        UniversalStreamingMultilingual,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FallbackAssemblyAITranscriberSpeechModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FallbackAssemblyAITranscriberSpeechModel value)
        {
            return value switch
            {
                FallbackAssemblyAITranscriberSpeechModel.AssemblyaiStt37Realtime => "assemblyai-stt-3-7-realtime",
                FallbackAssemblyAITranscriberSpeechModel.AssemblyaiStt37RealtimeAgent => "assemblyai-stt-3-7-realtime-agent",
                FallbackAssemblyAITranscriberSpeechModel.Universal35Pro => "universal-3-5-pro",
                FallbackAssemblyAITranscriberSpeechModel.Universal36Pro => "universal-3-6-pro",
                FallbackAssemblyAITranscriberSpeechModel.UniversalStreamingEnglish => "universal-streaming-english",
                FallbackAssemblyAITranscriberSpeechModel.UniversalStreamingMultilingual => "universal-streaming-multilingual",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FallbackAssemblyAITranscriberSpeechModel? ToEnum(string value)
        {
            return value switch
            {
                "assemblyai-stt-3-7-realtime" => FallbackAssemblyAITranscriberSpeechModel.AssemblyaiStt37Realtime,
                "assemblyai-stt-3-7-realtime-agent" => FallbackAssemblyAITranscriberSpeechModel.AssemblyaiStt37RealtimeAgent,
                "universal-3-5-pro" => FallbackAssemblyAITranscriberSpeechModel.Universal35Pro,
                "universal-3-6-pro" => FallbackAssemblyAITranscriberSpeechModel.Universal36Pro,
                "universal-streaming-english" => FallbackAssemblyAITranscriberSpeechModel.UniversalStreamingEnglish,
                "universal-streaming-multilingual" => FallbackAssemblyAITranscriberSpeechModel.UniversalStreamingMultilingual,
                _ => null,
            };
        }
    }
}