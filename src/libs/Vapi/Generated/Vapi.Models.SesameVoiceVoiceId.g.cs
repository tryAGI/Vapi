
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum SesameVoiceVoiceId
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
    public static class SesameVoiceVoiceIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SesameVoiceVoiceId value)
        {
            return value switch
            {
                SesameVoiceVoiceId.Cole => "Cole",
                SesameVoiceVoiceId.Elliot => "Elliot",
                SesameVoiceVoiceId.Hana => "Hana",
                SesameVoiceVoiceId.Harry => "Harry",
                SesameVoiceVoiceId.Lily => "Lily",
                SesameVoiceVoiceId.Neha => "Neha",
                SesameVoiceVoiceId.Paige => "Paige",
                SesameVoiceVoiceId.Rohan => "Rohan",
                SesameVoiceVoiceId.Savannah => "Savannah",
                SesameVoiceVoiceId.Spencer => "Spencer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SesameVoiceVoiceId? ToEnum(string value)
        {
            return value switch
            {
                "Cole" => SesameVoiceVoiceId.Cole,
                "Elliot" => SesameVoiceVoiceId.Elliot,
                "Hana" => SesameVoiceVoiceId.Hana,
                "Harry" => SesameVoiceVoiceId.Harry,
                "Lily" => SesameVoiceVoiceId.Lily,
                "Neha" => SesameVoiceVoiceId.Neha,
                "Paige" => SesameVoiceVoiceId.Paige,
                "Rohan" => SesameVoiceVoiceId.Rohan,
                "Savannah" => SesameVoiceVoiceId.Savannah,
                "Spencer" => SesameVoiceVoiceId.Spencer,
                _ => null,
            };
        }
    }
}