
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ToolRejectionPlan
    {
        /// <summary>
        /// This is the list of conditions that must be evaluated.<br/>
        /// Usage:<br/>
        /// - If all conditions match (AND logic), the tool call is rejected.<br/>
        /// - For OR logic at the top level, use a single 'group' condition with operator: 'OR'.<br/>
        /// @default [] - Empty array means tool always executes
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conditions")]
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.RegexCondition, global::Vapi.LiquidCondition, global::Vapi.GroupCondition>>? Conditions { get; set; }

        /// <summary>
        /// This is the message sent to the model as the tool result when this plan rejects a tool call.<br/>
        /// If not set, the model receives "Tool call rejected based on configured rejection plan".<br/>
        /// The text is sent as written; it is not rendered as a template.<br/>
        /// Takes effect only for orgs with the `enable-tool-rejection-custom-message` flag on.<br/>
        /// Do not put secrets here: it is sent to the model and logged.<br/>
        /// Example: The endCall tool call is rejected because the user did not tell an ending phrase yet.
        /// </summary>
        /// <example>The endCall tool call is rejected because the user did not tell an ending phrase yet.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolRejectionPlan" /> class.
        /// </summary>
        /// <param name="conditions">
        /// This is the list of conditions that must be evaluated.<br/>
        /// Usage:<br/>
        /// - If all conditions match (AND logic), the tool call is rejected.<br/>
        /// - For OR logic at the top level, use a single 'group' condition with operator: 'OR'.<br/>
        /// @default [] - Empty array means tool always executes
        /// </param>
        /// <param name="message">
        /// This is the message sent to the model as the tool result when this plan rejects a tool call.<br/>
        /// If not set, the model receives "Tool call rejected based on configured rejection plan".<br/>
        /// The text is sent as written; it is not rendered as a template.<br/>
        /// Takes effect only for orgs with the `enable-tool-rejection-custom-message` flag on.<br/>
        /// Do not put secrets here: it is sent to the model and logged.<br/>
        /// Example: The endCall tool call is rejected because the user did not tell an ending phrase yet.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ToolRejectionPlan(
            global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.RegexCondition, global::Vapi.LiquidCondition, global::Vapi.GroupCondition>>? conditions,
            string? message)
        {
            this.Conditions = conditions;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolRejectionPlan" /> class.
        /// </summary>
        public ToolRejectionPlan()
        {
        }

    }
}