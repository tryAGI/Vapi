
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGoogleVertexCredentialDTOProvider
    {
        /// <summary>
        ///
        /// </summary>
        GoogleVertex,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateGoogleVertexCredentialDTOProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGoogleVertexCredentialDTOProvider value)
        {
            return value switch
            {
                CreateGoogleVertexCredentialDTOProvider.GoogleVertex => "google-vertex",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGoogleVertexCredentialDTOProvider? ToEnum(string value)
        {
            return value switch
            {
                "google-vertex" => CreateGoogleVertexCredentialDTOProvider.GoogleVertex,
                _ => null,
            };
        }
    }
}