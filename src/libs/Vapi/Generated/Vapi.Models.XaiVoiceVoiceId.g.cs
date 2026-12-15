
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum XaiVoiceVoiceId
    {
        /// <summary>
        ///
        /// </summary>
        Ara,
        /// <summary>
        ///
        /// </summary>
        Eve,
        /// <summary>
        ///
        /// </summary>
        Leo,
        /// <summary>
        ///
        /// </summary>
        Rex,
        /// <summary>
        ///
        /// </summary>
        Sal,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class XaiVoiceVoiceIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this XaiVoiceVoiceId value)
        {
            return value switch
            {
                XaiVoiceVoiceId.Ara => "ara",
                XaiVoiceVoiceId.Eve => "eve",
                XaiVoiceVoiceId.Leo => "leo",
                XaiVoiceVoiceId.Rex => "rex",
                XaiVoiceVoiceId.Sal => "sal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static XaiVoiceVoiceId? ToEnum(string value)
        {
            return value switch
            {
                "ara" => XaiVoiceVoiceId.Ara,
                "eve" => XaiVoiceVoiceId.Eve,
                "leo" => XaiVoiceVoiceId.Leo,
                "rex" => XaiVoiceVoiceId.Rex,
                "sal" => XaiVoiceVoiceId.Sal,
                _ => null,
            };
        }
    }
}