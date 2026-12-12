
#nullable enable

namespace Vapi
{
    /// <summary>
    /// Additional top-level request fields for live HTTPS calls. Allowed fields<br/>
    /// override destructured metadata. Reserved keys: assistant, call, customer,<br/>
    /// function_call, functions, max_tokens, messages, metadata, model, n,<br/>
    /// parallel_tool_calls, phoneNumber, store, stream, stream_options,<br/>
    /// temperature, timestamp, tool_choice, tools. Use defaultsOmitEnabled to omit unset<br/>
    /// temperature and max_tokens. Null is not a deletion instruction; null<br/>
    /// and empty values may not survive an API read or dashboard publish.<br/>
    /// An assistant override replaces the saved extraBody entirely. Use {} in an<br/>
    /// override to clear it.<br/>
    /// Do not include secrets: the assembled request is logged.<br/>
    /// Does not apply to chat, Evals, WebSocket, or workflow requests.
    /// </summary>
    public sealed partial class CustomLLMModelExtraBody
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}