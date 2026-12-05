
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Skill
    {
        /// <summary>
        /// This is the label of the newest published version, e.g. "v3". Null until<br/>
        /// the first version is published.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latestVersion")]
        public string? LatestVersion { get; set; }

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
        /// This is the unique identifier for the skill.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// This is the unique identifier for the org that this skill belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrgId { get; set; }

        /// <summary>
        /// This is the ISO 8601 date-time string of when the skill was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// This is the ISO 8601 date-time string of when the skill was last updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Skill" /> class.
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
        /// <param name="id">
        /// This is the unique identifier for the skill.
        /// </param>
        /// <param name="orgId">
        /// This is the unique identifier for the org that this skill belongs to.
        /// </param>
        /// <param name="createdAt">
        /// This is the ISO 8601 date-time string of when the skill was created.
        /// </param>
        /// <param name="updatedAt">
        /// This is the ISO 8601 date-time string of when the skill was last updated.
        /// </param>
        /// <param name="latestVersion">
        /// This is the label of the newest published version, e.g. "v3". Null until<br/>
        /// the first version is published.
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
        public Skill(
            string name,
            string description,
            string content,
            string id,
            string orgId,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? latestVersion,
            global::System.Collections.Generic.IList<string>? toolNames,
            object? metadata)
        {
            this.LatestVersion = latestVersion;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.ToolNames = toolNames;
            this.Metadata = metadata;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.OrgId = orgId ?? throw new global::System.ArgumentNullException(nameof(orgId));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Skill" /> class.
        /// </summary>
        public Skill()
        {
        }

    }
}