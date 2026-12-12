
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillUsageAssistantDTO
    {
        /// <summary>
        /// This is the unique identifier of the assistant that uses the skill.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid AssistantId { get; set; }

        /// <summary>
        /// This is the name of the assistant, or null when it has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantName")]
        public string? AssistantName { get; set; }

        /// <summary>
        /// This is the saved assistant version that uses the skill, e.g. "v4". Null<br/>
        /// for the assistant's live configuration when it follows the skill through<br/>
        /// `model.skillIds`.<br/>
        /// Example: v4
        /// </summary>
        /// <example>v4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantVersion")]
        public string? AssistantVersion { get; set; }

        /// <summary>
        /// This is true for the assistant's live configuration or current version,<br/>
        /// and false for an older saved version that a squad or the traffic<br/>
        /// allocation in effect still routes calls to.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("isCurrentVersion")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsCurrentVersion { get; set; }

        /// <summary>
        /// This is the skill version the assistant version uses: the pinned label,<br/>
        /// e.g. "v2", or "latest" when it follows the skill through `model.skillIds`.<br/>
        /// Example: v2
        /// </summary>
        /// <example>v2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("skillVersion")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SkillVersion { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillUsageAssistantDTO" /> class.
        /// </summary>
        /// <param name="assistantId">
        /// This is the unique identifier of the assistant that uses the skill.
        /// </param>
        /// <param name="isCurrentVersion">
        /// This is true for the assistant's live configuration or current version,<br/>
        /// and false for an older saved version that a squad or the traffic<br/>
        /// allocation in effect still routes calls to.<br/>
        /// Example: true
        /// </param>
        /// <param name="skillVersion">
        /// This is the skill version the assistant version uses: the pinned label,<br/>
        /// e.g. "v2", or "latest" when it follows the skill through `model.skillIds`.<br/>
        /// Example: v2
        /// </param>
        /// <param name="assistantName">
        /// This is the name of the assistant, or null when it has none.
        /// </param>
        /// <param name="assistantVersion">
        /// This is the saved assistant version that uses the skill, e.g. "v4". Null<br/>
        /// for the assistant's live configuration when it follows the skill through<br/>
        /// `model.skillIds`.<br/>
        /// Example: v4
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillUsageAssistantDTO(
            global::System.Guid assistantId,
            bool isCurrentVersion,
            string skillVersion,
            string? assistantName,
            string? assistantVersion)
        {
            this.AssistantId = assistantId;
            this.AssistantName = assistantName;
            this.AssistantVersion = assistantVersion;
            this.IsCurrentVersion = isCurrentVersion;
            this.SkillVersion = skillVersion ?? throw new global::System.ArgumentNullException(nameof(skillVersion));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillUsageAssistantDTO" /> class.
        /// </summary>
        public SkillUsageAssistantDTO()
        {
        }

    }
}