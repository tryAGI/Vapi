
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum RimeAIModelProvider
    {
        /// <summary>
        ///
        /// </summary>
        RimeAi,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RimeAIModelProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RimeAIModelProvider value)
        {
            return value switch
            {
                RimeAIModelProvider.RimeAi => "rime-ai",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RimeAIModelProvider? ToEnum(string value)
        {
            return value switch
            {
                "rime-ai" => RimeAIModelProvider.RimeAi,
                _ => null,
            };
        }
    }
}