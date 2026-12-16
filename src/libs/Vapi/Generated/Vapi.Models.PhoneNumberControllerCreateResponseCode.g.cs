
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum PhoneNumberControllerCreateResponseCode
    {
        /// <summary>
        ///
        /// </summary>
        PhoneNumberAreaCodeUnavailable,
        /// <summary>
        ///
        /// </summary>
        PhoneNumberInventoryUnavailable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PhoneNumberControllerCreateResponseCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PhoneNumberControllerCreateResponseCode value)
        {
            return value switch
            {
                PhoneNumberControllerCreateResponseCode.PhoneNumberAreaCodeUnavailable => "PHONE_NUMBER_AREA_CODE_UNAVAILABLE",
                PhoneNumberControllerCreateResponseCode.PhoneNumberInventoryUnavailable => "PHONE_NUMBER_INVENTORY_UNAVAILABLE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PhoneNumberControllerCreateResponseCode? ToEnum(string value)
        {
            return value switch
            {
                "PHONE_NUMBER_AREA_CODE_UNAVAILABLE" => PhoneNumberControllerCreateResponseCode.PhoneNumberAreaCodeUnavailable,
                "PHONE_NUMBER_INVENTORY_UNAVAILABLE" => PhoneNumberControllerCreateResponseCode.PhoneNumberInventoryUnavailable,
                _ => null,
            };
        }
    }
}