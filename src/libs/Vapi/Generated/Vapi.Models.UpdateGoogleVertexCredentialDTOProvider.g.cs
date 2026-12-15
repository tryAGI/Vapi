
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateGoogleVertexCredentialDTOProvider
    {
        /// <summary>
        ///
        /// </summary>
        GoogleVertex,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateGoogleVertexCredentialDTOProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateGoogleVertexCredentialDTOProvider value)
        {
            return value switch
            {
                UpdateGoogleVertexCredentialDTOProvider.GoogleVertex => "google-vertex",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateGoogleVertexCredentialDTOProvider? ToEnum(string value)
        {
            return value switch
            {
                "google-vertex" => UpdateGoogleVertexCredentialDTOProvider.GoogleVertex,
                _ => null,
            };
        }
    }
}