
#nullable enable

namespace Vapi
{
    /// <summary>
    /// Resolution of web call video recordings. Defaults to `720p`.<br/>
    /// Older web SDKs still use `720p` when retrying from the client.<br/>
    /// Default Value: 720p
    /// </summary>
    public enum ArtifactPlanVideoRecordingResolution
    {
        /// <summary>
        ///
        /// </summary>
        x1080p,
        /// <summary>
        ///
        /// </summary>
        x720p,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ArtifactPlanVideoRecordingResolutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ArtifactPlanVideoRecordingResolution value)
        {
            return value switch
            {
                ArtifactPlanVideoRecordingResolution.x1080p => "1080p",
                ArtifactPlanVideoRecordingResolution.x720p => "720p",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ArtifactPlanVideoRecordingResolution? ToEnum(string value)
        {
            return value switch
            {
                "1080p" => ArtifactPlanVideoRecordingResolution.x1080p,
                "720p" => ArtifactPlanVideoRecordingResolution.x720p,
                _ => null,
            };
        }
    }
}