
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum FallbackSesameVoiceVoiceId
    {
        /// <summary>
        ///
        /// </summary>
        Cole,
        /// <summary>
        ///
        /// </summary>
        Elliot,
        /// <summary>
        ///
        /// </summary>
        Hana,
        /// <summary>
        ///
        /// </summary>
        Harry,
        /// <summary>
        ///
        /// </summary>
        Lily,
        /// <summary>
        ///
        /// </summary>
        Neha,
        /// <summary>
        ///
        /// </summary>
        Paige,
        /// <summary>
        ///
        /// </summary>
        Rohan,
        /// <summary>
        ///
        /// </summary>
        Savannah,
        /// <summary>
        ///
        /// </summary>
        Spencer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FallbackSesameVoiceVoiceIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FallbackSesameVoiceVoiceId value)
        {
            return value switch
            {
                FallbackSesameVoiceVoiceId.Cole => "Cole",
                FallbackSesameVoiceVoiceId.Elliot => "Elliot",
                FallbackSesameVoiceVoiceId.Hana => "Hana",
                FallbackSesameVoiceVoiceId.Harry => "Harry",
                FallbackSesameVoiceVoiceId.Lily => "Lily",
                FallbackSesameVoiceVoiceId.Neha => "Neha",
                FallbackSesameVoiceVoiceId.Paige => "Paige",
                FallbackSesameVoiceVoiceId.Rohan => "Rohan",
                FallbackSesameVoiceVoiceId.Savannah => "Savannah",
                FallbackSesameVoiceVoiceId.Spencer => "Spencer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FallbackSesameVoiceVoiceId? ToEnum(string value)
        {
            return value switch
            {
                "Cole" => FallbackSesameVoiceVoiceId.Cole,
                "Elliot" => FallbackSesameVoiceVoiceId.Elliot,
                "Hana" => FallbackSesameVoiceVoiceId.Hana,
                "Harry" => FallbackSesameVoiceVoiceId.Harry,
                "Lily" => FallbackSesameVoiceVoiceId.Lily,
                "Neha" => FallbackSesameVoiceVoiceId.Neha,
                "Paige" => FallbackSesameVoiceVoiceId.Paige,
                "Rohan" => FallbackSesameVoiceVoiceId.Rohan,
                "Savannah" => FallbackSesameVoiceVoiceId.Savannah,
                "Spencer" => FallbackSesameVoiceVoiceId.Spencer,
                _ => null,
            };
        }
    }
}