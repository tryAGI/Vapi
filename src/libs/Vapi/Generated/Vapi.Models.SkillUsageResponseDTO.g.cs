
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillUsageResponseDTO
    {
        /// <summary>
        /// These are the assistants that use the skill: followers of the latest<br/>
        /// version first, then each saved assistant version that uses it and still<br/>
        /// serves calls (its current version, or an older one a squad or the<br/>
        /// traffic allocation in effect routes to).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("results")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vapi.SkillUsageAssistantDTO> Results { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillUsageResponseDTO" /> class.
        /// </summary>
        /// <param name="results">
        /// These are the assistants that use the skill: followers of the latest<br/>
        /// version first, then each saved assistant version that uses it and still<br/>
        /// serves calls (its current version, or an older one a squad or the<br/>
        /// traffic allocation in effect routes to).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillUsageResponseDTO(
            global::System.Collections.Generic.IList<global::Vapi.SkillUsageAssistantDTO> results)
        {
            this.Results = results ?? throw new global::System.ArgumentNullException(nameof(results));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillUsageResponseDTO" /> class.
        /// </summary>
        public SkillUsageResponseDTO()
        {
        }

    }
}