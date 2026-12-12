
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TransferAssistant
    {
        /// <summary>
        /// Optional name for the transfer assistant<br/>
        /// Default Value: transfer-assistant<br/>
        /// Example: Sales Transfer Assistant
        /// </summary>
        /// <example>Sales Transfer Assistant</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Model configuration for the transfer assistant
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.TransferAssistantModel Model { get; set; }

        /// <summary>
        /// These are the options for the transfer assistant's voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.AssemblyAIVoice, global::Vapi.AzureVoice, global::Vapi.CartesiaVoice, global::Vapi.CustomVoice, global::Vapi.DeepgramVoice, global::Vapi.ElevenLabsVoice, global::Vapi.HumeVoice, global::Vapi.LMNTVoice, global::Vapi.NeuphonicVoice, global::Vapi.OpenAIVoice, global::Vapi.PlayHTVoice, global::Vapi.WellSaidVoice, global::Vapi.RimeAIVoice, global::Vapi.SmallestAIVoice, global::Vapi.VapiVoice, global::Vapi.SesameVoice, global::Vapi.InworldVoice, global::Vapi.MinimaxVoice, global::Vapi.XaiVoice, global::Vapi.MicrosoftVoice>))]
        public global::Vapi.OneOf<global::Vapi.AssemblyAIVoice, global::Vapi.AzureVoice, global::Vapi.CartesiaVoice, global::Vapi.CustomVoice, global::Vapi.DeepgramVoice, global::Vapi.ElevenLabsVoice, global::Vapi.HumeVoice, global::Vapi.LMNTVoice, global::Vapi.NeuphonicVoice, global::Vapi.OpenAIVoice, global::Vapi.PlayHTVoice, global::Vapi.WellSaidVoice, global::Vapi.RimeAIVoice, global::Vapi.SmallestAIVoice, global::Vapi.VapiVoice, global::Vapi.SesameVoice, global::Vapi.InworldVoice, global::Vapi.MinimaxVoice, global::Vapi.XaiVoice, global::Vapi.MicrosoftVoice>? Voice { get; set; }

        /// <summary>
        /// These are the options for the transfer assistant's transcriber.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcriber")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.AssemblyAITranscriber, global::Vapi.AzureSpeechTranscriber, global::Vapi.CustomTranscriber, global::Vapi.DeepgramTranscriber, global::Vapi.ElevenLabsTranscriber, global::Vapi.GladiaTranscriber, global::Vapi.GoogleTranscriber, global::Vapi.SpeechmaticsTranscriber, global::Vapi.TalkscriberTranscriber, global::Vapi.OpenAITranscriber, global::Vapi.CartesiaTranscriber, global::Vapi.SonioxTranscriber, global::Vapi.XaiTranscriber, global::Vapi.Reson8Transcriber, global::Vapi.VapiTranscriber>))]
        public global::Vapi.OneOf<global::Vapi.AssemblyAITranscriber, global::Vapi.AzureSpeechTranscriber, global::Vapi.CustomTranscriber, global::Vapi.DeepgramTranscriber, global::Vapi.ElevenLabsTranscriber, global::Vapi.GladiaTranscriber, global::Vapi.GoogleTranscriber, global::Vapi.SpeechmaticsTranscriber, global::Vapi.TalkscriberTranscriber, global::Vapi.OpenAITranscriber, global::Vapi.CartesiaTranscriber, global::Vapi.SonioxTranscriber, global::Vapi.XaiTranscriber, global::Vapi.Reson8Transcriber, global::Vapi.VapiTranscriber>? Transcriber { get; set; }

        /// <summary>
        /// This is the first message that the transfer assistant will say.<br/>
        /// This can also be a URL to a custom audio file.<br/>
        /// If unspecified, assistant will wait for user to speak and use the model to respond once they speak.<br/>
        /// Example: Hello! I understand you need to be transferred. Let me connect you.
        /// </summary>
        /// <example>Hello! I understand you need to be transferred. Let me connect you.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstMessage")]
        public string? FirstMessage { get; set; }

        /// <summary>
        /// This is the background sound in the transfer assistant call. Default for phone calls is 'office' and default for web calls is 'off'.<br/>
        /// Bundled sounds: 'office', 'white-noise', 'city', 'crowd' and 'farm'. GPT Live assistants don't play 'office'.<br/>
        /// You can also provide a custom sound by providing a URL to an audio file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backgroundSound")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.TransferAssistantBackgroundSound?, string>))]
        public global::Vapi.OneOf<global::Vapi.TransferAssistantBackgroundSound?, string>? BackgroundSound { get; set; }

        /// <summary>
        /// This is the plan for when the transfer assistant should start talking.<br/>
        /// You should configure this if the transfer assistant needs different endpointing behavior than the base assistant.<br/>
        /// If this is not set, the transfer assistant will inherit the start speaking plan from the base assistant.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startSpeakingPlan")]
        public global::Vapi.StartSpeakingPlan? StartSpeakingPlan { get; set; }

        /// <summary>
        /// This is the mode for the first message. Default is 'assistant-speaks-first'.<br/>
        /// Use:<br/>
        /// - 'assistant-speaks-first' to have the assistant speak first.<br/>
        /// - 'assistant-waits-for-user' to have the assistant wait for the user to speak first.<br/>
        /// - 'assistant-speaks-first-with-model-generated-message' to have the assistant speak first with a message generated by the model based on the conversation state.<br/>
        /// @default 'assistant-speaks-first'<br/>
        /// Example: assistant-speaks-first
        /// </summary>
        /// <example>assistant-speaks-first</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstMessageMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.TransferAssistantFirstMessageModeJsonConverter))]
        public global::Vapi.TransferAssistantFirstMessageMode? FirstMessageMode { get; set; }

        /// <summary>
        /// This is the maximum duration in seconds for the transfer assistant conversation.<br/>
        /// After this time, the transfer will be cancelled automatically.<br/>
        /// @default 120<br/>
        /// Example: 120
        /// </summary>
        /// <example>120</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxDurationSeconds")]
        public double? MaxDurationSeconds { get; set; }

        /// <summary>
        /// This decides whether the transfer assistant runs the main assistant's hooks on the operator leg of a `warm-transfer-experimental` transfer. The operator is the "customer" there. When unset or `true`, the transfer assistant runs all of the main assistant's hooks, plus `hooks`. When `false`, it runs only `hooks`, plus the main assistant's `call.ending` hooks. An `endCall` in an inherited `customer.speech.timeout` hook ends the whole call when the operator is silent, so set this to `false` to stop that.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantHooksInheritEnabled")]
        public bool? AssistantHooksInheritEnabled { get; set; }

        /// <summary>
        /// These are the hooks the transfer assistant runs on the operator leg of a `warm-transfer-experimental` transfer. The operator is the "customer" there, so `customer.speech.timeout` fires on operator silence. Whether the main assistant's other hooks also run on the operator leg depends on `assistantHooksInheritEnabled`. These hooks run after them. `call.ending` and `call.timeElapsed` are not allowed here. The main assistant's `call.ending` hooks are kept automatically. Time-elapsed hooks are not armed on the operator leg. An `endCall` tool in these hooks ends the whole call, not only the operator leg. A `tool` action must carry an inline `tool`, because `toolId` is not resolved for the transfer assistant.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hooks")]
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.CallHookAssistantSpeechInterrupted, global::Vapi.CallHookCustomerSpeechInterrupted, global::Vapi.CallHookCustomerSpeechTimeout, global::Vapi.CallHookModelResponseTimeout, global::Vapi.CallHookTranscriberEndpointedSpeechLowConfidence>>? Hooks { get; set; }

        /// <summary>
        /// This enables filtering of noise and background speech while the user is talking.<br/>
        /// Features:<br/>
        /// - Smart denoising using Krisp<br/>
        /// - Fourier denoising<br/>
        /// Smart denoising can be combined with or used independently of Fourier denoising.<br/>
        /// Order of precedence:<br/>
        /// - Smart denoising<br/>
        /// - Fourier denoising
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backgroundSpeechDenoisingPlan")]
        public global::Vapi.BackgroundSpeechDenoisingPlan? BackgroundSpeechDenoisingPlan { get; set; }

        /// <summary>
        /// This is the number of seconds of silence to wait before ending the call. Defaults to 30.<br/>
        /// @default 30
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("silenceTimeoutSeconds")]
        public double? SilenceTimeoutSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TransferAssistant" /> class.
        /// </summary>
        /// <param name="model">
        /// Model configuration for the transfer assistant
        /// </param>
        /// <param name="name">
        /// Optional name for the transfer assistant<br/>
        /// Default Value: transfer-assistant<br/>
        /// Example: Sales Transfer Assistant
        /// </param>
        /// <param name="voice">
        /// These are the options for the transfer assistant's voice.
        /// </param>
        /// <param name="transcriber">
        /// These are the options for the transfer assistant's transcriber.
        /// </param>
        /// <param name="firstMessage">
        /// This is the first message that the transfer assistant will say.<br/>
        /// This can also be a URL to a custom audio file.<br/>
        /// If unspecified, assistant will wait for user to speak and use the model to respond once they speak.<br/>
        /// Example: Hello! I understand you need to be transferred. Let me connect you.
        /// </param>
        /// <param name="backgroundSound">
        /// This is the background sound in the transfer assistant call. Default for phone calls is 'office' and default for web calls is 'off'.<br/>
        /// Bundled sounds: 'office', 'white-noise', 'city', 'crowd' and 'farm'. GPT Live assistants don't play 'office'.<br/>
        /// You can also provide a custom sound by providing a URL to an audio file.
        /// </param>
        /// <param name="startSpeakingPlan">
        /// This is the plan for when the transfer assistant should start talking.<br/>
        /// You should configure this if the transfer assistant needs different endpointing behavior than the base assistant.<br/>
        /// If this is not set, the transfer assistant will inherit the start speaking plan from the base assistant.
        /// </param>
        /// <param name="firstMessageMode">
        /// This is the mode for the first message. Default is 'assistant-speaks-first'.<br/>
        /// Use:<br/>
        /// - 'assistant-speaks-first' to have the assistant speak first.<br/>
        /// - 'assistant-waits-for-user' to have the assistant wait for the user to speak first.<br/>
        /// - 'assistant-speaks-first-with-model-generated-message' to have the assistant speak first with a message generated by the model based on the conversation state.<br/>
        /// @default 'assistant-speaks-first'<br/>
        /// Example: assistant-speaks-first
        /// </param>
        /// <param name="maxDurationSeconds">
        /// This is the maximum duration in seconds for the transfer assistant conversation.<br/>
        /// After this time, the transfer will be cancelled automatically.<br/>
        /// @default 120<br/>
        /// Example: 120
        /// </param>
        /// <param name="assistantHooksInheritEnabled">
        /// This decides whether the transfer assistant runs the main assistant's hooks on the operator leg of a `warm-transfer-experimental` transfer. The operator is the "customer" there. When unset or `true`, the transfer assistant runs all of the main assistant's hooks, plus `hooks`. When `false`, it runs only `hooks`, plus the main assistant's `call.ending` hooks. An `endCall` in an inherited `customer.speech.timeout` hook ends the whole call when the operator is silent, so set this to `false` to stop that.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="hooks">
        /// These are the hooks the transfer assistant runs on the operator leg of a `warm-transfer-experimental` transfer. The operator is the "customer" there, so `customer.speech.timeout` fires on operator silence. Whether the main assistant's other hooks also run on the operator leg depends on `assistantHooksInheritEnabled`. These hooks run after them. `call.ending` and `call.timeElapsed` are not allowed here. The main assistant's `call.ending` hooks are kept automatically. Time-elapsed hooks are not armed on the operator leg. An `endCall` tool in these hooks ends the whole call, not only the operator leg. A `tool` action must carry an inline `tool`, because `toolId` is not resolved for the transfer assistant.
        /// </param>
        /// <param name="backgroundSpeechDenoisingPlan">
        /// This enables filtering of noise and background speech while the user is talking.<br/>
        /// Features:<br/>
        /// - Smart denoising using Krisp<br/>
        /// - Fourier denoising<br/>
        /// Smart denoising can be combined with or used independently of Fourier denoising.<br/>
        /// Order of precedence:<br/>
        /// - Smart denoising<br/>
        /// - Fourier denoising
        /// </param>
        /// <param name="silenceTimeoutSeconds">
        /// This is the number of seconds of silence to wait before ending the call. Defaults to 30.<br/>
        /// @default 30
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TransferAssistant(
            global::Vapi.TransferAssistantModel model,
            string? name,
            global::Vapi.OneOf<global::Vapi.AssemblyAIVoice, global::Vapi.AzureVoice, global::Vapi.CartesiaVoice, global::Vapi.CustomVoice, global::Vapi.DeepgramVoice, global::Vapi.ElevenLabsVoice, global::Vapi.HumeVoice, global::Vapi.LMNTVoice, global::Vapi.NeuphonicVoice, global::Vapi.OpenAIVoice, global::Vapi.PlayHTVoice, global::Vapi.WellSaidVoice, global::Vapi.RimeAIVoice, global::Vapi.SmallestAIVoice, global::Vapi.VapiVoice, global::Vapi.SesameVoice, global::Vapi.InworldVoice, global::Vapi.MinimaxVoice, global::Vapi.XaiVoice, global::Vapi.MicrosoftVoice>? voice,
            global::Vapi.OneOf<global::Vapi.AssemblyAITranscriber, global::Vapi.AzureSpeechTranscriber, global::Vapi.CustomTranscriber, global::Vapi.DeepgramTranscriber, global::Vapi.ElevenLabsTranscriber, global::Vapi.GladiaTranscriber, global::Vapi.GoogleTranscriber, global::Vapi.SpeechmaticsTranscriber, global::Vapi.TalkscriberTranscriber, global::Vapi.OpenAITranscriber, global::Vapi.CartesiaTranscriber, global::Vapi.SonioxTranscriber, global::Vapi.XaiTranscriber, global::Vapi.Reson8Transcriber, global::Vapi.VapiTranscriber>? transcriber,
            string? firstMessage,
            global::Vapi.OneOf<global::Vapi.TransferAssistantBackgroundSound?, string>? backgroundSound,
            global::Vapi.StartSpeakingPlan? startSpeakingPlan,
            global::Vapi.TransferAssistantFirstMessageMode? firstMessageMode,
            double? maxDurationSeconds,
            bool? assistantHooksInheritEnabled,
            global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.CallHookAssistantSpeechInterrupted, global::Vapi.CallHookCustomerSpeechInterrupted, global::Vapi.CallHookCustomerSpeechTimeout, global::Vapi.CallHookModelResponseTimeout, global::Vapi.CallHookTranscriberEndpointedSpeechLowConfidence>>? hooks,
            global::Vapi.BackgroundSpeechDenoisingPlan? backgroundSpeechDenoisingPlan,
            double? silenceTimeoutSeconds)
        {
            this.Name = name;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Voice = voice;
            this.Transcriber = transcriber;
            this.FirstMessage = firstMessage;
            this.BackgroundSound = backgroundSound;
            this.StartSpeakingPlan = startSpeakingPlan;
            this.FirstMessageMode = firstMessageMode;
            this.MaxDurationSeconds = maxDurationSeconds;
            this.AssistantHooksInheritEnabled = assistantHooksInheritEnabled;
            this.Hooks = hooks;
            this.BackgroundSpeechDenoisingPlan = backgroundSpeechDenoisingPlan;
            this.SilenceTimeoutSeconds = silenceTimeoutSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TransferAssistant" /> class.
        /// </summary>
        public TransferAssistant()
        {
        }

    }
}