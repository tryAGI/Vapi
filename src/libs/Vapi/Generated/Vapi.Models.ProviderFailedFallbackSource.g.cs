
#nullable enable

namespace Vapi
{
    /// <summary>
    /// Whether the customer configured the replacement or Vapi selected it.
    /// </summary>
    public enum ProviderFailedFallbackSource
    {
        /// <summary>
        ///
        /// </summary>
        Customer,
        /// <summary>
        ///
        /// </summary>
        Vapi,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderFailedFallbackSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderFailedFallbackSource value)
        {
            return value switch
            {
                ProviderFailedFallbackSource.Customer => "customer",
                ProviderFailedFallbackSource.Vapi => "vapi",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderFailedFallbackSource? ToEnum(string value)
        {
            return value switch
            {
                "customer" => ProviderFailedFallbackSource.Customer,
                "vapi" => ProviderFailedFallbackSource.Vapi,
                _ => null,
            };
        }
    }
}