
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is the Rime speech-to-speech model that will be used. Requires a Rime AI voice.
    /// </summary>
    public enum RimeAIModelModel
    {
        /// <summary>
        ///
        /// </summary>
        Prism,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RimeAIModelModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RimeAIModelModel value)
        {
            return value switch
            {
                RimeAIModelModel.Prism => "prism",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RimeAIModelModel? ToEnum(string value)
        {
            return value switch
            {
                "prism" => RimeAIModelModel.Prism,
                _ => null,
            };
        }
    }
}