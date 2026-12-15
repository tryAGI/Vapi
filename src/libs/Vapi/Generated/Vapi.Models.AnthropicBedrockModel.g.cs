
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnthropicBedrockModel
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
        /// The provider identifier for Anthropic via AWS Bedrock.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.AnthropicBedrockModelProviderJsonConverter))]
        public global::Vapi.AnthropicBedrockModelProvider Provider { get; set; }

        /// <summary>
        /// The specific Anthropic/Claude model that will be used via Bedrock.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.AnthropicBedrockModelModelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.AnthropicBedrockModelModel Model { get; set; }

        /// <summary>
        /// At most one same-provider Bedrock fallback model, tried if the primary fails. Cannot be combined with thinking in this release. Resolution uses the call's Bedrock credential region (or ANTHROPIC_BEDROCK_AWS_REGION). Names with no inference profile in that region are skipped and warned, never remapped to US or global. On Vapi EU, fallback names without an EU inference profile are rejected at write time.<br/>
        /// Example: [claude-haiku-4-5-20251001]
        /// </summary>
        /// <example>[claude-haiku-4-5-20251001]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallbackModels")]
        public global::System.Collections.Generic.IList<global::Vapi.AnthropicBedrockModelFallbackModel>? FallbackModels { get; set; }

        /// <summary>
        /// Reasoning effort for claude-haiku-5-5. `none` turns thinking off. `low` to `max`<br/>
        /// use adaptive thinking at that effort; higher effort can add latency before the<br/>
        /// model speaks. Unset means `none`. Rejected for every other model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoningEffort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.AnthropicBedrockModelReasoningEffortJsonConverter))]
        public global::Vapi.AnthropicBedrockModelReasoningEffort? ReasoningEffort { get; set; }

        /// <summary>
        /// Optional configuration for Anthropic's thinking feature.<br/>
        /// Only applicable for models that support a thinking budget.<br/>
        /// Set maxTokens greater than thinking.budgetTokens; the default cap is too small.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thinking")]
        public global::Vapi.AnthropicThinkingConfig? Thinking { get; set; }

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
        /// Initializes a new instance of the <see cref="AnthropicBedrockModel" /> class.
        /// </summary>
        /// <param name="model">
        /// The specific Anthropic/Claude model that will be used via Bedrock.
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
        /// The provider identifier for Anthropic via AWS Bedrock.
        /// </param>
        /// <param name="fallbackModels">
        /// At most one same-provider Bedrock fallback model, tried if the primary fails. Cannot be combined with thinking in this release. Resolution uses the call's Bedrock credential region (or ANTHROPIC_BEDROCK_AWS_REGION). Names with no inference profile in that region are skipped and warned, never remapped to US or global. On Vapi EU, fallback names without an EU inference profile are rejected at write time.<br/>
        /// Example: [claude-haiku-4-5-20251001]
        /// </param>
        /// <param name="reasoningEffort">
        /// Reasoning effort for claude-haiku-5-5. `none` turns thinking off. `low` to `max`<br/>
        /// use adaptive thinking at that effort; higher effort can add latency before the<br/>
        /// model speaks. Unset means `none`. Rejected for every other model.
        /// </param>
        /// <param name="thinking">
        /// Optional configuration for Anthropic's thinking feature.<br/>
        /// Only applicable for models that support a thinking budget.<br/>
        /// Set maxTokens greater than thinking.budgetTokens; the default cap is too small.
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
        public AnthropicBedrockModel(
            global::Vapi.AnthropicBedrockModelModel model,
            global::System.Collections.Generic.IList<global::Vapi.OpenAIMessage>? messages,
            global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.CreateApiRequestToolDTO, global::Vapi.CreateBashToolDTO, global::Vapi.CreateCodeToolDTO, global::Vapi.CreateComputerToolDTO, global::Vapi.CreateDtmfToolDTO, global::Vapi.CreateEndCallToolDTO, global::Vapi.CreateFunctionToolDTO, global::Vapi.CreateGoHighLevelCalendarAvailabilityToolDTO, global::Vapi.CreateGoHighLevelCalendarEventCreateToolDTO, global::Vapi.CreateGoHighLevelContactCreateToolDTO, global::Vapi.CreateGoHighLevelContactGetToolDTO, global::Vapi.CreateGoogleCalendarCheckAvailabilityToolDTO, global::Vapi.CreateGoogleCalendarCreateEventToolDTO, global::Vapi.CreateGoogleSheetsRowAppendToolDTO, global::Vapi.CreateHandoffToolDTO, global::Vapi.CreateMcpToolDTO, global::Vapi.CreateQueryToolDTO, global::Vapi.CreateSlackSendMessageToolDTO, global::Vapi.CreateSmsToolDTO, global::Vapi.CreateTextEditorToolDTO, global::Vapi.CreateTransferCallToolDTO, global::Vapi.CreateSipRequestToolDTO, global::Vapi.CreateVoicemailToolDTO>>? tools,
            global::System.Collections.Generic.IList<string>? toolIds,
            global::System.Collections.Generic.IList<global::Vapi.ToolRef>? toolRefs,
            global::Vapi.CreateCustomKnowledgeBaseDTO? knowledgeBase,
            global::Vapi.AnthropicBedrockModelProvider provider,
            global::System.Collections.Generic.IList<global::Vapi.AnthropicBedrockModelFallbackModel>? fallbackModels,
            global::Vapi.AnthropicBedrockModelReasoningEffort? reasoningEffort,
            global::Vapi.AnthropicThinkingConfig? thinking,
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
            this.Model = model;
            this.FallbackModels = fallbackModels;
            this.ReasoningEffort = reasoningEffort;
            this.Thinking = thinking;
            this.Temperature = temperature;
            this.MaxTokens = maxTokens;
            this.EmotionRecognitionEnabled = emotionRecognitionEnabled;
            this.NumFastTurns = numFastTurns;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnthropicBedrockModel" /> class.
        /// </summary>
        public AnthropicBedrockModel()
        {
        }

    }
}