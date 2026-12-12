
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum FallbackAssemblyAIVoiceLanguage
    {
        /// <summary>
        ///
        /// </summary>
        De,
        /// <summary>
        ///
        /// </summary>
        En,
        /// <summary>
        ///
        /// </summary>
        Es,
        /// <summary>
        ///
        /// </summary>
        Fr,
        /// <summary>
        ///
        /// </summary>
        It,
        /// <summary>
        ///
        /// </summary>
        Pt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FallbackAssemblyAIVoiceLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FallbackAssemblyAIVoiceLanguage value)
        {
            return value switch
            {
                FallbackAssemblyAIVoiceLanguage.De => "de",
                FallbackAssemblyAIVoiceLanguage.En => "en",
                FallbackAssemblyAIVoiceLanguage.Es => "es",
                FallbackAssemblyAIVoiceLanguage.Fr => "fr",
                FallbackAssemblyAIVoiceLanguage.It => "it",
                FallbackAssemblyAIVoiceLanguage.Pt => "pt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FallbackAssemblyAIVoiceLanguage? ToEnum(string value)
        {
            return value switch
            {
                "de" => FallbackAssemblyAIVoiceLanguage.De,
                "en" => FallbackAssemblyAIVoiceLanguage.En,
                "es" => FallbackAssemblyAIVoiceLanguage.Es,
                "fr" => FallbackAssemblyAIVoiceLanguage.Fr,
                "it" => FallbackAssemblyAIVoiceLanguage.It,
                "pt" => FallbackAssemblyAIVoiceLanguage.Pt,
                _ => null,
            };
        }
    }
}