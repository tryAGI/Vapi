
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillVersion
    {
        /// <summary>
        /// Optional human-readable label for this version. Pass `null` to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("versionName")]
        public string? VersionName { get; set; }

        /// <summary>
        /// Optional description for this version. Pass `null` to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("versionDescription")]
        public string? VersionDescription { get; set; }

        /// <summary>
        /// This is the skill name at the time of this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// This is the skill description at the time of this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Markdown instructions loaded into the conversation when the assistant<br/>
        /// calls the `load_skill` tool. Supports call variables such as<br/>
        /// `{{customer.number}}`, filled in when the skill loads.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// This is the skill metadata at the time of this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// These are the function names of the tools the skill owned at the time of<br/>
        /// this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolNames")]
        public global::System.Collections.Generic.IList<string>? ToolNames { get; set; }

        /// <summary>
        /// This is the unique identifier for the version row.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// This is the unique identifier for the org that owns this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrgId { get; set; }

        /// <summary>
        /// This is the unique identifier for the skill this version was snapshotted from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skillId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SkillId { get; set; }

        /// <summary>
        /// This is the public monotonic version label, e.g. "v1".<br/>
        /// System-owned and incremented per skill; never user-supplied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Version { get; set; }

        /// <summary>
        /// This is the SHA-256 hex of the snapshotted content used for no-op detection.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configHash")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConfigHash { get; set; }

        /// <summary>
        /// This is the prior version label (vN-1). Null on v1 or for branch roots.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parentVersion")]
        public string? ParentVersion { get; set; }

        /// <summary>
        /// This is the actor that wrote this version. Email when created via JWT, null when created via API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// This is the soft-delete timestamp. Null when active.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deletedAt")]
        public global::System.DateTime? DeletedAt { get; set; }

        /// <summary>
        /// This is the ISO 8601 date-time string of when the version was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillVersion" /> class.
        /// </summary>
        /// <param name="id">
        /// This is the unique identifier for the version row.
        /// </param>
        /// <param name="orgId">
        /// This is the unique identifier for the org that owns this version.
        /// </param>
        /// <param name="skillId">
        /// This is the unique identifier for the skill this version was snapshotted from.
        /// </param>
        /// <param name="version">
        /// This is the public monotonic version label, e.g. "v1".<br/>
        /// System-owned and incremented per skill; never user-supplied.
        /// </param>
        /// <param name="configHash">
        /// This is the SHA-256 hex of the snapshotted content used for no-op detection.
        /// </param>
        /// <param name="createdAt">
        /// This is the ISO 8601 date-time string of when the version was created.
        /// </param>
        /// <param name="versionName">
        /// Optional human-readable label for this version. Pass `null` to clear.
        /// </param>
        /// <param name="versionDescription">
        /// Optional description for this version. Pass `null` to clear.
        /// </param>
        /// <param name="name">
        /// This is the skill name at the time of this version.
        /// </param>
        /// <param name="description">
        /// This is the skill description at the time of this version.
        /// </param>
        /// <param name="content">
        /// Markdown instructions loaded into the conversation when the assistant<br/>
        /// calls the `load_skill` tool. Supports call variables such as<br/>
        /// `{{customer.number}}`, filled in when the skill loads.
        /// </param>
        /// <param name="metadata">
        /// This is the skill metadata at the time of this version.
        /// </param>
        /// <param name="toolNames">
        /// These are the function names of the tools the skill owned at the time of<br/>
        /// this version.
        /// </param>
        /// <param name="parentVersion">
        /// This is the prior version label (vN-1). Null on v1 or for branch roots.
        /// </param>
        /// <param name="createdBy">
        /// This is the actor that wrote this version. Email when created via JWT, null when created via API.
        /// </param>
        /// <param name="deletedAt">
        /// This is the soft-delete timestamp. Null when active.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillVersion(
            string id,
            string orgId,
            string skillId,
            string version,
            string configHash,
            global::System.DateTime createdAt,
            string? versionName,
            string? versionDescription,
            string? name,
            string? description,
            string? content,
            object? metadata,
            global::System.Collections.Generic.IList<string>? toolNames,
            string? parentVersion,
            string? createdBy,
            global::System.DateTime? deletedAt)
        {
            this.VersionName = versionName;
            this.VersionDescription = versionDescription;
            this.Name = name;
            this.Description = description;
            this.Content = content;
            this.Metadata = metadata;
            this.ToolNames = toolNames;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.OrgId = orgId ?? throw new global::System.ArgumentNullException(nameof(orgId));
            this.SkillId = skillId ?? throw new global::System.ArgumentNullException(nameof(skillId));
            this.Version = version ?? throw new global::System.ArgumentNullException(nameof(version));
            this.ConfigHash = configHash ?? throw new global::System.ArgumentNullException(nameof(configHash));
            this.ParentVersion = parentVersion;
            this.CreatedBy = createdBy;
            this.DeletedAt = deletedAt;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillVersion" /> class.
        /// </summary>
        public SkillVersion()
        {
        }

    }
}