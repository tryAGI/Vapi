
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is the name of the model. Ex. cognitivecomputations/dolphin-mixtral-8x7b<br/>
    /// Default Value: phonic-1.1
    /// </summary>
    public enum PhonicModelModel
    {
        /// <summary>
        ///
        /// </summary>
        Phonic1,
        /// <summary>
        ///
        /// </summary>
        Phonic11,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PhonicModelModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PhonicModelModel value)
        {
            return value switch
            {
                PhonicModelModel.Phonic1 => "phonic-1",
                PhonicModelModel.Phonic11 => "phonic-1.1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PhonicModelModel? ToEnum(string value)
        {
            return value switch
            {
                "phonic-1" => PhonicModelModel.Phonic1,
                "phonic-1.1" => PhonicModelModel.Phonic11,
                _ => null,
            };
        }
    }
}