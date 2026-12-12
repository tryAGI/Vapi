
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenAIModel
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
        /// Configuration for the GPT-Live speaker.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaker")]
        public global::Vapi.OpenAISpeaker? Speaker { get; set; }

        /// <summary>
        /// Configuration for the reasoner supporting the GPT-Live speaker.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoner")]
        public global::Vapi.OpenAIReasoner? Reasoner { get; set; }

        /// <summary>
        /// This is the provider that will be used for the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OpenAIModelProviderJsonConverter))]
        public global::Vapi.OpenAIModelProvider Provider { get; set; }

        /// <summary>
        /// This is the OpenAI model that will be used.<br/>
        /// For GPT-Live configuration and supported settings, see https://docs.vapi.ai/gpt-live/overview.<br/>
        /// When using Vapi OpenAI or your own Azure Credentials, you have the option to specify the region for the selected model. This shouldn't be specified unless you have a specific reason to do so. Vapi will automatically find the fastest region that make sense.<br/>
        /// This is helpful when you are required to comply with Data Residency rules. Learn more about Azure regions here https://azure.microsoft.com/en-us/explore/global-infrastructure/data-residency/.<br/>
        /// @default undefined
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OpenAIModelModelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.OpenAIModelModel Model { get; set; }

        /// <summary>
        /// These are the fallback models that will be used if the primary model fails. This shouldn't be specified unless you have a specific reason to do so. Vapi will automatically find the fastest fallbacks that make sense.<br/>
        /// Example: [gpt-4-0125-preview, gpt-4-0613]
        /// </summary>
        /// <example>[gpt-4-0125-preview, gpt-4-0613]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallbackModels")]
        public global::System.Collections.Generic.IList<global::Vapi.OpenAIModelFallbackModel>? FallbackModels { get; set; }

        /// <summary>
        /// Azure OpenAI doesn't support `maxLength` right now https://learn.microsoft.com/en-us/azure/ai-services/openai/how-to/structured-outputs?tabs=python-secure%2Cdotnet-entra-id&amp;pivots=programming-language-csharp#unsupported-type-specific-keywords. Need to strip.<br/>
        /// - `strip-parameters-with-unsupported-validation` will strip parameters with unsupported validation.<br/>
        /// - `strip-unsupported-validation` will keep the parameters but strip unsupported validation.<br/>
        /// @default `strip-unsupported-validation`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolStrictCompatibilityMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OpenAIModelToolStrictCompatibilityModeJsonConverter))]
        public global::Vapi.OpenAIModelToolStrictCompatibilityMode? ToolStrictCompatibilityMode { get; set; }

        /// <summary>
        /// This controls the prompt cache retention policy for models that support extended caching (GPT-4.1, GPT-5 series).<br/>
        /// - `in_memory`: Default behavior, cache retained in GPU memory only<br/>
        /// - `24h`: Extended caching, keeps cached prefixes active for up to 24 hours by offloading to GPU-local storage<br/>
        /// Only applies to models: gpt-5.6-sol, gpt-5.6-terra, gpt-5.6-luna, gpt-5.5, chat-latest, gpt-5.4, gpt-5.4-mini, gpt-5.4-nano, gpt-5.2, gpt-5.1, gpt-5.1-codex, gpt-5.1-codex-mini, gpt-5.1-chat-latest, gpt-5, gpt-5-codex, gpt-4.1<br/>
        /// @default undefined (uses API default which is 'in_memory')
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptCacheRetention")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OpenAIModelPromptCacheRetentionJsonConverter))]
        public global::Vapi.OpenAIModelPromptCacheRetention? PromptCacheRetention { get; set; }

        /// <summary>
        /// This is the prompt cache key for models that support extended caching (GPT-4.1, GPT-5 series).<br/>
        /// Providing a cache key allows you to share cached prefixes across requests.<br/>
        /// @default undefined
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptCacheKey")]
        public string? PromptCacheKey { get; set; }

        /// <summary>
        /// This is the OpenAI service tier to request.<br/>
        /// - `fast`: requests Fast mode, which gives faster responses at a higher per-token rate. How much faster depends on the model.<br/>
        /// - `priority`: the old name for `fast`, accepted and billed the same.<br/>
        /// - `default`: standard processing.<br/>
        /// - `auto`: the default when unset. On Vapi's OpenAI keys this is standard processing; on your own OpenAI key, OpenAI applies your project's default tier.<br/>
        /// OpenAI sets Fast mode rates per model, and they are not a fixed multiple of the standard rates. Vapi bills them only when OpenAI reports that it served the request in Fast mode. Otherwise the request is billed at standard rates, for example when Fast mode isn't available for the model on Vapi, OpenAI downgrades the request, or the request runs on Azure OpenAI.<br/>
        /// Supported models and their Fast mode rates: https://docs.vapi.ai/providers/model/openai
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceTier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OpenAIModelServiceTierJsonConverter))]
        public global::Vapi.OpenAIModelServiceTier? ServiceTier { get; set; }

        /// <summary>
        /// Reasoning effort for reasoning-capable OpenAI models.<br/>
        /// For `gpt-realtime-2`: forwarded to V2 stream's session.update as `reasoning.effort`.<br/>
        /// For non-realtime OpenAI models, model-aware validation limits newly public<br/>
        /// values while preserving the existing four-value storage contract.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoningEffort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OpenAIModelReasoningEffortJsonConverter))]
        public global::Vapi.OpenAIModelReasoningEffort? ReasoningEffort { get; set; }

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
        /// Initializes a new instance of the <see cref="OpenAIModel" /> class.
        /// </summary>
        /// <param name="model">
        /// This is the OpenAI model that will be used.<br/>
        /// For GPT-Live configuration and supported settings, see https://docs.vapi.ai/gpt-live/overview.<br/>
        /// When using Vapi OpenAI or your own Azure Credentials, you have the option to specify the region for the selected model. This shouldn't be specified unless you have a specific reason to do so. Vapi will automatically find the fastest region that make sense.<br/>
        /// This is helpful when you are required to comply with Data Residency rules. Learn more about Azure regions here https://azure.microsoft.com/en-us/explore/global-infrastructure/data-residency/.<br/>
        /// @default undefined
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
        /// <param name="speaker">
        /// Configuration for the GPT-Live speaker.
        /// </param>
        /// <param name="reasoner">
        /// Configuration for the reasoner supporting the GPT-Live speaker.
        /// </param>
        /// <param name="provider">
        /// This is the provider that will be used for the model.
        /// </param>
        /// <param name="fallbackModels">
        /// These are the fallback models that will be used if the primary model fails. This shouldn't be specified unless you have a specific reason to do so. Vapi will automatically find the fastest fallbacks that make sense.<br/>
        /// Example: [gpt-4-0125-preview, gpt-4-0613]
        /// </param>
        /// <param name="toolStrictCompatibilityMode">
        /// Azure OpenAI doesn't support `maxLength` right now https://learn.microsoft.com/en-us/azure/ai-services/openai/how-to/structured-outputs?tabs=python-secure%2Cdotnet-entra-id&amp;pivots=programming-language-csharp#unsupported-type-specific-keywords. Need to strip.<br/>
        /// - `strip-parameters-with-unsupported-validation` will strip parameters with unsupported validation.<br/>
        /// - `strip-unsupported-validation` will keep the parameters but strip unsupported validation.<br/>
        /// @default `strip-unsupported-validation`
        /// </param>
        /// <param name="promptCacheRetention">
        /// This controls the prompt cache retention policy for models that support extended caching (GPT-4.1, GPT-5 series).<br/>
        /// - `in_memory`: Default behavior, cache retained in GPU memory only<br/>
        /// - `24h`: Extended caching, keeps cached prefixes active for up to 24 hours by offloading to GPU-local storage<br/>
        /// Only applies to models: gpt-5.6-sol, gpt-5.6-terra, gpt-5.6-luna, gpt-5.5, chat-latest, gpt-5.4, gpt-5.4-mini, gpt-5.4-nano, gpt-5.2, gpt-5.1, gpt-5.1-codex, gpt-5.1-codex-mini, gpt-5.1-chat-latest, gpt-5, gpt-5-codex, gpt-4.1<br/>
        /// @default undefined (uses API default which is 'in_memory')
        /// </param>
        /// <param name="promptCacheKey">
        /// This is the prompt cache key for models that support extended caching (GPT-4.1, GPT-5 series).<br/>
        /// Providing a cache key allows you to share cached prefixes across requests.<br/>
        /// @default undefined
        /// </param>
        /// <param name="serviceTier">
        /// This is the OpenAI service tier to request.<br/>
        /// - `fast`: requests Fast mode, which gives faster responses at a higher per-token rate. How much faster depends on the model.<br/>
        /// - `priority`: the old name for `fast`, accepted and billed the same.<br/>
        /// - `default`: standard processing.<br/>
        /// - `auto`: the default when unset. On Vapi's OpenAI keys this is standard processing; on your own OpenAI key, OpenAI applies your project's default tier.<br/>
        /// OpenAI sets Fast mode rates per model, and they are not a fixed multiple of the standard rates. Vapi bills them only when OpenAI reports that it served the request in Fast mode. Otherwise the request is billed at standard rates, for example when Fast mode isn't available for the model on Vapi, OpenAI downgrades the request, or the request runs on Azure OpenAI.<br/>
        /// Supported models and their Fast mode rates: https://docs.vapi.ai/providers/model/openai
        /// </param>
        /// <param name="reasoningEffort">
        /// Reasoning effort for reasoning-capable OpenAI models.<br/>
        /// For `gpt-realtime-2`: forwarded to V2 stream's session.update as `reasoning.effort`.<br/>
        /// For non-realtime OpenAI models, model-aware validation limits newly public<br/>
        /// values while preserving the existing four-value storage contract.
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
        public OpenAIModel(
            global::Vapi.OpenAIModelModel model,
            global::System.Collections.Generic.IList<global::Vapi.OpenAIMessage>? messages,
            global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.CreateApiRequestToolDTO, global::Vapi.CreateBashToolDTO, global::Vapi.CreateCodeToolDTO, global::Vapi.CreateComputerToolDTO, global::Vapi.CreateDtmfToolDTO, global::Vapi.CreateEndCallToolDTO, global::Vapi.CreateFunctionToolDTO, global::Vapi.CreateGoHighLevelCalendarAvailabilityToolDTO, global::Vapi.CreateGoHighLevelCalendarEventCreateToolDTO, global::Vapi.CreateGoHighLevelContactCreateToolDTO, global::Vapi.CreateGoHighLevelContactGetToolDTO, global::Vapi.CreateGoogleCalendarCheckAvailabilityToolDTO, global::Vapi.CreateGoogleCalendarCreateEventToolDTO, global::Vapi.CreateGoogleSheetsRowAppendToolDTO, global::Vapi.CreateHandoffToolDTO, global::Vapi.CreateMcpToolDTO, global::Vapi.CreateQueryToolDTO, global::Vapi.CreateSlackSendMessageToolDTO, global::Vapi.CreateSmsToolDTO, global::Vapi.CreateTextEditorToolDTO, global::Vapi.CreateTransferCallToolDTO, global::Vapi.CreateSipRequestToolDTO, global::Vapi.CreateVoicemailToolDTO>>? tools,
            global::System.Collections.Generic.IList<string>? toolIds,
            global::System.Collections.Generic.IList<global::Vapi.ToolRef>? toolRefs,
            global::Vapi.CreateCustomKnowledgeBaseDTO? knowledgeBase,
            global::Vapi.OpenAISpeaker? speaker,
            global::Vapi.OpenAIReasoner? reasoner,
            global::Vapi.OpenAIModelProvider provider,
            global::System.Collections.Generic.IList<global::Vapi.OpenAIModelFallbackModel>? fallbackModels,
            global::Vapi.OpenAIModelToolStrictCompatibilityMode? toolStrictCompatibilityMode,
            global::Vapi.OpenAIModelPromptCacheRetention? promptCacheRetention,
            string? promptCacheKey,
            global::Vapi.OpenAIModelServiceTier? serviceTier,
            global::Vapi.OpenAIModelReasoningEffort? reasoningEffort,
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
            this.Speaker = speaker;
            this.Reasoner = reasoner;
            this.Provider = provider;
            this.Model = model;
            this.FallbackModels = fallbackModels;
            this.ToolStrictCompatibilityMode = toolStrictCompatibilityMode;
            this.PromptCacheRetention = promptCacheRetention;
            this.PromptCacheKey = promptCacheKey;
            this.ServiceTier = serviceTier;
            this.ReasoningEffort = reasoningEffort;
            this.Temperature = temperature;
            this.MaxTokens = maxTokens;
            this.EmotionRecognitionEnabled = emotionRecognitionEnabled;
            this.NumFastTurns = numFastTurns;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAIModel" /> class.
        /// </summary>
        public OpenAIModel()
        {
        }

    }
}