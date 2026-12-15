
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomLLMModel
    {
        /// <summary>
        /// This is the starting state for the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        public global::System.Collections.Generic.IList<global::Vapi.OpenAIMessage>? Messages { get; set; }

        /// <summary>
        /// These are the tools that the assistant can use during the call. To use existing tools, use `toolIds`.<br/>
        /// Both `tools` and `toolIds` can be used together.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.CreateApiRequestToolDTO, global::Vapi.CreateBashToolDTO, global::Vapi.CreateCodeToolDTO, global::Vapi.CreateComputerToolDTO, global::Vapi.CreateDtmfToolDTO, global::Vapi.CreateEndCallToolDTO, global::Vapi.CreateFunctionToolDTO, global::Vapi.CreateGoHighLevelCalendarAvailabilityToolDTO, global::Vapi.CreateGoHighLevelCalendarEventCreateToolDTO, global::Vapi.CreateGoHighLevelContactCreateToolDTO, global::Vapi.CreateGoHighLevelContactGetToolDTO, global::Vapi.CreateGoogleCalendarCheckAvailabilityToolDTO, global::Vapi.CreateGoogleCalendarCreateEventToolDTO, global::Vapi.CreateGoogleSheetsRowAppendToolDTO, global::Vapi.CreateHandoffToolDTO, global::Vapi.CreateMcpToolDTO, global::Vapi.CreateQueryToolDTO, global::Vapi.CreateSlackSendMessageToolDTO, global::Vapi.CreateSmsToolDTO, global::Vapi.CreateTextEditorToolDTO, global::Vapi.CreateTransferCallToolDTO, global::Vapi.CreateSipRequestToolDTO, global::Vapi.CreateVoicemailToolDTO>>? Tools { get; set; }

        /// <summary>
        /// These are the tools that the assistant can use during the call. To use transient tools, use `tools`.<br/>
        /// Both `tools` and `toolIds` can be used together.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolIds")]
        public global::System.Collections.Generic.IList<string>? ToolIds { get; set; }

        /// <summary>
        /// These are version-pinned references to tools. Each entry pins a specific<br/>
        /// version of a tool by `(toolId, version)`. When the same `toolId` appears<br/>
        /// in both `toolIds` and `toolRefs[]`, the `toolRefs` pin wins (the<br/>
        /// `toolIds` entry is dropped at write time).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolRefs")]
        public global::System.Collections.Generic.IList<global::Vapi.ToolRef>? ToolRefs { get; set; }

        /// <summary>
        /// These are the options for the knowledge base.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledgeBase")]
        public global::Vapi.CreateCustomKnowledgeBaseDTO? KnowledgeBase { get; set; }

        /// <summary>
        /// This is the provider that will be used for the model. Any service, including your own server, that is compatible with the OpenAI API can be used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.CustomLLMModelProviderJsonConverter))]
        public global::Vapi.CustomLLMModelProvider Provider { get; set; }

        /// <summary>
        /// On live HTTPS calls, send temperature and max_tokens only when the model<br/>
        /// configuration sets temperature and maxTokens, respectively.<br/>
        /// This overrides top-level values from destructured metadata.<br/>
        /// Does not apply to chat, Evals, WebSocket, or workflow requests.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultsOmitEnabled")]
        public bool? DefaultsOmitEnabled { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("extraBody")]
        public object? ExtraBody { get; set; }

        /// <summary>
        /// This determines whether metadata is sent in requests to the custom provider.<br/>
        /// - `off` will not send any metadata. payload will look like `{ messages }`<br/>
        /// - `variable` will send `assistant.metadata` as a variable on the payload. payload will look like `{ messages, metadata }`<br/>
        /// - `destructured` will send `assistant.metadata` fields directly on the payload. payload will look like `{ messages, ...metadata }`<br/>
        /// Further, `variable` and `destructured` will send `call`, `phoneNumber`, and `customer` objects in the payload.<br/>
        /// Default is `variable`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadataSendMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.CustomLLMModelMetadataSendModeJsonConverter))]
        public global::Vapi.CustomLLMModelMetadataSendMode? MetadataSendMode { get; set; }

        /// <summary>
        /// Custom headers to send with requests. These headers can override default OpenAI headers except for Authorization (which should be specified using a custom-llm credential).<br/>
        /// Example: {"X-Custom-Header":"value"}
        /// </summary>
        /// <example>{"X-Custom-Header":"value"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// These is the URL we'll use for the OpenAI client's `baseURL`. Ex. https://openrouter.ai/api/v1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// This determines whether the transcriber's word level confidence is sent in requests to the custom provider. Default is false.<br/>
        /// This only works for Deepgram transcribers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wordLevelConfidenceEnabled")]
        public bool? WordLevelConfidenceEnabled { get; set; }

        /// <summary>
        /// This sets the timeout for the connection to the custom provider without needing to stream any tokens back. Default is 20 seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeoutSeconds")]
        public double? TimeoutSeconds { get; set; }

        /// <summary>
        /// This is the name of the model. Ex. cognitivecomputations/dolphin-mixtral-8x7b
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// This is the temperature that will be used for calls. Default is 0.5.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        /// <summary>
        /// This is the max number of tokens that the assistant will be allowed to generate<br/>
        /// in each turn of the conversation. Default is 250.<br/>
        /// On gpt-6-luna, claude-haiku-5-5, and claude-sonnet-5-5 no cap is applied<br/>
        /// unless you set one. The Claude models send their 128,000-token maximum.<br/>
        /// Reasoning uses output tokens, so a small cap can leave the reply empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxTokens")]
        public double? MaxTokens { get; set; }

        /// <summary>
        /// This determines whether we detect user's emotion while they speak and send it as an additional info to model.<br/>
        /// Default `false` because the model is usually are good at understanding the user's emotion from text.<br/>
        /// @default false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emotionRecognitionEnabled")]
        public bool? EmotionRecognitionEnabled { get; set; }

        /// <summary>
        /// This sets how many turns at the start of the conversation to use a smaller, faster model from the same provider before switching to the primary model. Example, gpt-3.5-turbo if provider is openai.<br/>
        /// Default is 0.<br/>
        /// @default 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("numFastTurns")]
        public double? NumFastTurns { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomLLMModel" /> class.
        /// </summary>
        /// <param name="url">
        /// These is the URL we'll use for the OpenAI client's `baseURL`. Ex. https://openrouter.ai/api/v1
        /// </param>
        /// <param name="model">
        /// This is the name of the model. Ex. cognitivecomputations/dolphin-mixtral-8x7b
        /// </param>
        /// <param name="messages">
        /// This is the starting state for the conversation.
        /// </param>
        /// <param name="tools">
        /// These are the tools that the assistant can use during the call. To use existing tools, use `toolIds`.<br/>
        /// Both `tools` and `toolIds` can be used together.
        /// </param>
        /// <param name="toolIds">
        /// These are the tools that the assistant can use during the call. To use transient tools, use `tools`.<br/>
        /// Both `tools` and `toolIds` can be used together.
        /// </param>
        /// <param name="toolRefs">
        /// These are version-pinned references to tools. Each entry pins a specific<br/>
        /// version of a tool by `(toolId, version)`. When the same `toolId` appears<br/>
        /// in both `toolIds` and `toolRefs[]`, the `toolRefs` pin wins (the<br/>
        /// `toolIds` entry is dropped at write time).
        /// </param>
        /// <param name="knowledgeBase">
        /// These are the options for the knowledge base.
        /// </param>
        /// <param name="provider">
        /// This is the provider that will be used for the model. Any service, including your own server, that is compatible with the OpenAI API can be used.
        /// </param>
        /// <param name="defaultsOmitEnabled">
        /// On live HTTPS calls, send temperature and max_tokens only when the model<br/>
        /// configuration sets temperature and maxTokens, respectively.<br/>
        /// This overrides top-level values from destructured metadata.<br/>
        /// Does not apply to chat, Evals, WebSocket, or workflow requests.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="extraBody">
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
        /// </param>
        /// <param name="metadataSendMode">
        /// This determines whether metadata is sent in requests to the custom provider.<br/>
        /// - `off` will not send any metadata. payload will look like `{ messages }`<br/>
        /// - `variable` will send `assistant.metadata` as a variable on the payload. payload will look like `{ messages, metadata }`<br/>
        /// - `destructured` will send `assistant.metadata` fields directly on the payload. payload will look like `{ messages, ...metadata }`<br/>
        /// Further, `variable` and `destructured` will send `call`, `phoneNumber`, and `customer` objects in the payload.<br/>
        /// Default is `variable`.
        /// </param>
        /// <param name="headers">
        /// Custom headers to send with requests. These headers can override default OpenAI headers except for Authorization (which should be specified using a custom-llm credential).<br/>
        /// Example: {"X-Custom-Header":"value"}
        /// </param>
        /// <param name="wordLevelConfidenceEnabled">
        /// This determines whether the transcriber's word level confidence is sent in requests to the custom provider. Default is false.<br/>
        /// This only works for Deepgram transcribers.
        /// </param>
        /// <param name="timeoutSeconds">
        /// This sets the timeout for the connection to the custom provider without needing to stream any tokens back. Default is 20 seconds.
        /// </param>
        /// <param name="temperature">
        /// This is the temperature that will be used for calls. Default is 0.5.
        /// </param>
        /// <param name="maxTokens">
        /// This is the max number of tokens that the assistant will be allowed to generate<br/>
        /// in each turn of the conversation. Default is 250.<br/>
        /// On gpt-6-luna, claude-haiku-5-5, and claude-sonnet-5-5 no cap is applied<br/>
        /// unless you set one. The Claude models send their 128,000-token maximum.<br/>
        /// Reasoning uses output tokens, so a small cap can leave the reply empty.
        /// </param>
        /// <param name="emotionRecognitionEnabled">
        /// This determines whether we detect user's emotion while they speak and send it as an additional info to model.<br/>
        /// Default `false` because the model is usually are good at understanding the user's emotion from text.<br/>
        /// @default false
        /// </param>
        /// <param name="numFastTurns">
        /// This sets how many turns at the start of the conversation to use a smaller, faster model from the same provider before switching to the primary model. Example, gpt-3.5-turbo if provider is openai.<br/>
        /// Default is 0.<br/>
        /// @default 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomLLMModel(
            string url,
            string model,
            global::System.Collections.Generic.IList<global::Vapi.OpenAIMessage>? messages,
            global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.CreateApiRequestToolDTO, global::Vapi.CreateBashToolDTO, global::Vapi.CreateCodeToolDTO, global::Vapi.CreateComputerToolDTO, global::Vapi.CreateDtmfToolDTO, global::Vapi.CreateEndCallToolDTO, global::Vapi.CreateFunctionToolDTO, global::Vapi.CreateGoHighLevelCalendarAvailabilityToolDTO, global::Vapi.CreateGoHighLevelCalendarEventCreateToolDTO, global::Vapi.CreateGoHighLevelContactCreateToolDTO, global::Vapi.CreateGoHighLevelContactGetToolDTO, global::Vapi.CreateGoogleCalendarCheckAvailabilityToolDTO, global::Vapi.CreateGoogleCalendarCreateEventToolDTO, global::Vapi.CreateGoogleSheetsRowAppendToolDTO, global::Vapi.CreateHandoffToolDTO, global::Vapi.CreateMcpToolDTO, global::Vapi.CreateQueryToolDTO, global::Vapi.CreateSlackSendMessageToolDTO, global::Vapi.CreateSmsToolDTO, global::Vapi.CreateTextEditorToolDTO, global::Vapi.CreateTransferCallToolDTO, global::Vapi.CreateSipRequestToolDTO, global::Vapi.CreateVoicemailToolDTO>>? tools,
            global::System.Collections.Generic.IList<string>? toolIds,
            global::System.Collections.Generic.IList<global::Vapi.ToolRef>? toolRefs,
            global::Vapi.CreateCustomKnowledgeBaseDTO? knowledgeBase,
            global::Vapi.CustomLLMModelProvider provider,
            bool? defaultsOmitEnabled,
            object? extraBody,
            global::Vapi.CustomLLMModelMetadataSendMode? metadataSendMode,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            bool? wordLevelConfidenceEnabled,
            double? timeoutSeconds,
            double? temperature,
            double? maxTokens,
            bool? emotionRecognitionEnabled,
            double? numFastTurns)
        {
            this.Messages = messages;
            this.Tools = tools;
            this.ToolIds = toolIds;
            this.ToolRefs = toolRefs;
            this.KnowledgeBase = knowledgeBase;
            this.Provider = provider;
            this.DefaultsOmitEnabled = defaultsOmitEnabled;
            this.ExtraBody = extraBody;
            this.MetadataSendMode = metadataSendMode;
            this.Headers = headers;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.WordLevelConfidenceEnabled = wordLevelConfidenceEnabled;
            this.TimeoutSeconds = timeoutSeconds;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Temperature = temperature;
            this.MaxTokens = maxTokens;
            this.EmotionRecognitionEnabled = emotionRecognitionEnabled;
            this.NumFastTurns = numFastTurns;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomLLMModel" /> class.
        /// </summary>
        public CustomLLMModel()
        {
        }

    }
}