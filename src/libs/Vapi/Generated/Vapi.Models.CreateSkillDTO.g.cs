
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateSkillDTO
    {
        /// <summary>
        /// This is the name of the skill. The assistant sees it in the `load_skill`<br/>
        /// tool, so it must be lowercase letters, digits and single hyphens<br/>
        /// (kebab-case), at most 64 characters.<br/>
        /// Example: refund-policy
        /// </summary>
        /// <example>refund-policy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// This is the description of the skill. The assistant reads it to decide<br/>
        /// when to load the skill, so say what it covers and when to use it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// Markdown instructions loaded into the conversation when the assistant<br/>
        /// calls the `load_skill` tool. Supports call variables such as<br/>
        /// `{{customer.number}}`, filled in when the skill loads.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Content { get; set; }

        /// <summary>
        /// These are the function names of the assistant tools this skill owns.<br/>
        /// Until the assistant loads this skill in a conversation, a call to one of<br/>
        /// them is refused with a note to load the skill first, so the procedure's<br/>
        /// steps are in front of the model before it acts. A tool that several<br/>
        /// skills list is allowed once any of them is loaded. Leave it empty for a<br/>
        /// skill that only gives instructions.<br/>
        /// Example: [make_payment]
        /// </summary>
        /// <example>[make_payment]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolNames")]
        public global::System.Collections.Generic.IList<string>? ToolNames { get; set; }

        /// <summary>
        /// This is optional metadata stored with the skill, such as the remaining<br/>
        /// frontmatter fields of an imported SKILL.md. Vapi stores it as given and<br/>
        /// does not read it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSkillDTO" /> class.
        /// </summary>
        /// <param name="name">
        /// This is the name of the skill. The assistant sees it in the `load_skill`<br/>
        /// tool, so it must be lowercase letters, digits and single hyphens<br/>
        /// (kebab-case), at most 64 characters.<br/>
        /// Example: refund-policy
        /// </param>
        /// <param name="description">
        /// This is the description of the skill. The assistant reads it to decide<br/>
        /// when to load the skill, so say what it covers and when to use it.
        /// </param>
        /// <param name="content">
        /// Markdown instructions loaded into the conversation when the assistant<br/>
        /// calls the `load_skill` tool. Supports call variables such as<br/>
        /// `{{customer.number}}`, filled in when the skill loads.
        /// </param>
        /// <param name="toolNames">
        /// These are the function names of the assistant tools this skill owns.<br/>
        /// Until the assistant loads this skill in a conversation, a call to one of<br/>
        /// them is refused with a note to load the skill first, so the procedure's<br/>
        /// steps are in front of the model before it acts. A tool that several<br/>
        /// skills list is allowed once any of them is loaded. Leave it empty for a<br/>
        /// skill that only gives instructions.<br/>
        /// Example: [make_payment]
        /// </param>
        /// <param name="metadata">
        /// This is optional metadata stored with the skill, such as the remaining<br/>
        /// frontmatter fields of an imported SKILL.md. Vapi stores it as given and<br/>
        /// does not read it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateSkillDTO(
            string name,
            string description,
            string content,
            global::System.Collections.Generic.IList<string>? toolNames,
            object? metadata)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.ToolNames = toolNames;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSkillDTO" /> class.
        /// </summary>
        public CreateSkillDTO()
        {
        }

    }
}