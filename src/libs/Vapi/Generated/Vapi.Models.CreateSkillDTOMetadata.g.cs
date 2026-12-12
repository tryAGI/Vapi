
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is optional metadata stored with the skill, such as the remaining<br/>
    /// frontmatter fields of an imported SKILL.md. Vapi stores it as given and<br/>
    /// does not read it.
    /// </summary>
    public sealed partial class CreateSkillDTOMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}