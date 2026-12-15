
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is the model that was used during the call.<br/>
    /// When the cost is attributed to the configured assistant model, it matches<br/>
    /// one of the following:<br/>
    /// - `call.assistant.model`,<br/>
    /// - `call.assistantId-&gt;model`,<br/>
    /// - `call.squad[n].assistant.model`,<br/>
    /// - `call.squad[n].assistantId-&gt;model`,<br/>
    /// - `call.squadId-&gt;[n].assistant.model`,<br/>
    /// - `call.squadId-&gt;[n].assistantId-&gt;model`.<br/>
    /// GPT-Live reports the provider-selected model when available, otherwise the<br/>
    /// checkpoint requested at session startup. This can differ from the assistant model.
    /// </summary>
    public sealed partial class ModelCostModel
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}