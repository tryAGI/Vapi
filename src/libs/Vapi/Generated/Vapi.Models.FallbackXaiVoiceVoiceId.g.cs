
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum FallbackXaiVoiceVoiceId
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
    public static class FallbackXaiVoiceVoiceIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FallbackXaiVoiceVoiceId value)
        {
            return value switch
            {
                FallbackXaiVoiceVoiceId.Ara => "ara",
                FallbackXaiVoiceVoiceId.Eve => "eve",
                FallbackXaiVoiceVoiceId.Leo => "leo",
                FallbackXaiVoiceVoiceId.Rex => "rex",
                FallbackXaiVoiceVoiceId.Sal => "sal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FallbackXaiVoiceVoiceId? ToEnum(string value)
        {
            return value switch
            {
                "ara" => FallbackXaiVoiceVoiceId.Ara,
                "eve" => FallbackXaiVoiceVoiceId.Eve,
                "leo" => FallbackXaiVoiceVoiceId.Leo,
                "rex" => FallbackXaiVoiceVoiceId.Rex,
                "sal" => FallbackXaiVoiceVoiceId.Sal,
                _ => null,
            };
        }
    }
}