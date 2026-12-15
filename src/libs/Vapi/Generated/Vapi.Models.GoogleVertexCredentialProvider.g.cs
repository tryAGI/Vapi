
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum GoogleVertexCredentialProvider
    {
        /// <summary>
        ///
        /// </summary>
        GoogleVertex,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GoogleVertexCredentialProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GoogleVertexCredentialProvider value)
        {
            return value switch
            {
                GoogleVertexCredentialProvider.GoogleVertex => "google-vertex",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GoogleVertexCredentialProvider? ToEnum(string value)
        {
            return value switch
            {
                "google-vertex" => GoogleVertexCredentialProvider.GoogleVertex,
                _ => null,
            };
        }
    }
}