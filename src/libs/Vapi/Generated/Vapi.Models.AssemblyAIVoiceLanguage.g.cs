
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum AssemblyAIVoiceLanguage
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
    public static class AssemblyAIVoiceLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AssemblyAIVoiceLanguage value)
        {
            return value switch
            {
                AssemblyAIVoiceLanguage.De => "de",
                AssemblyAIVoiceLanguage.En => "en",
                AssemblyAIVoiceLanguage.Es => "es",
                AssemblyAIVoiceLanguage.Fr => "fr",
                AssemblyAIVoiceLanguage.It => "it",
                AssemblyAIVoiceLanguage.Pt => "pt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AssemblyAIVoiceLanguage? ToEnum(string value)
        {
            return value switch
            {
                "de" => AssemblyAIVoiceLanguage.De,
                "en" => AssemblyAIVoiceLanguage.En,
                "es" => AssemblyAIVoiceLanguage.Es,
                "fr" => AssemblyAIVoiceLanguage.Fr,
                "it" => AssemblyAIVoiceLanguage.It,
                "pt" => AssemblyAIVoiceLanguage.Pt,
                _ => null,
            };
        }
    }
}