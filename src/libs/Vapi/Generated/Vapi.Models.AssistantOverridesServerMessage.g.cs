
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public enum AssistantOverridesServerMessage
    {
        /// <summary>
        ///
        /// </summary>
        AssistantSpeechStarted,
        /// <summary>
        ///
        /// </summary>
        AssistantStarted,
        /// <summary>
        ///
        /// </summary>
        CallArtifactUpload,
        /// <summary>
        ///
        /// </summary>
        CallDeleteFailed,
        /// <summary>
        ///
        /// </summary>
        CallDeleted,
        /// <summary>
        ///
        /// </summary>
        ChatCreated,
        /// <summary>
        ///
        /// </summary>
        ChatDeleted,
        /// <summary>
        ///
        /// </summary>
        ConversationUpdate,
        /// <summary>
        ///
        /// </summary>
        EndOfCallReport,
        /// <summary>
        ///
        /// </summary>
        FunctionCall,
        /// <summary>
        ///
        /// </summary>
        HandoffDestinationRequest,
        /// <summary>
        ///
        /// </summary>
        Hang,
        /// <summary>
        ///
        /// </summary>
        LanguageChangeDetected,
        /// <summary>
        ///
        /// </summary>
        LanguageChanged,
        /// <summary>
        ///
        /// </summary>
        ModelOutput,
        /// <summary>
        ///
        /// </summary>
        PhoneCallControl,
        /// <summary>
        ///
        /// </summary>
        ProviderFailed,
        /// <summary>
        ///
        /// </summary>
        SessionCreated,
        /// <summary>
        ///
        /// </summary>
        SessionDeleted,
        /// <summary>
        ///
        /// </summary>
        SessionUpdated,
        /// <summary>
        ///
        /// </summary>
        SpeechUpdate,
        /// <summary>
        ///
        /// </summary>
        StatusUpdate,
        /// <summary>
        ///
        /// </summary>
        ToolCalls,
        /// <summary>
        ///
        /// </summary>
        Transcript,
        /// <summary>
        ///
        /// </summary>
        TranscripttranscriptType__final_,
        /// <summary>
        ///
        /// </summary>
        TransferDestinationRequest,
        /// <summary>
        ///
        /// </summary>
        TransferUpdate,
        /// <summary>
        ///
        /// </summary>
        UserInterrupted,
        /// <summary>
        ///
        /// </summary>
        VoiceInput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AssistantOverridesServerMessageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AssistantOverridesServerMessage value)
        {
            return value switch
            {
                AssistantOverridesServerMessage.AssistantSpeechStarted => "assistant.speechStarted",
                AssistantOverridesServerMessage.AssistantStarted => "assistant.started",
                AssistantOverridesServerMessage.CallArtifactUpload => "call.artifact.upload",
                AssistantOverridesServerMessage.CallDeleteFailed => "call.delete.failed",
                AssistantOverridesServerMessage.CallDeleted => "call.deleted",
                AssistantOverridesServerMessage.ChatCreated => "chat.created",
                AssistantOverridesServerMessage.ChatDeleted => "chat.deleted",
                AssistantOverridesServerMessage.ConversationUpdate => "conversation-update",
                AssistantOverridesServerMessage.EndOfCallReport => "end-of-call-report",
                AssistantOverridesServerMessage.FunctionCall => "function-call",
                AssistantOverridesServerMessage.HandoffDestinationRequest => "handoff-destination-request",
                AssistantOverridesServerMessage.Hang => "hang",
                AssistantOverridesServerMessage.LanguageChangeDetected => "language-change-detected",
                AssistantOverridesServerMessage.LanguageChanged => "language-changed",
                AssistantOverridesServerMessage.ModelOutput => "model-output",
                AssistantOverridesServerMessage.PhoneCallControl => "phone-call-control",
                AssistantOverridesServerMessage.ProviderFailed => "provider.failed",
                AssistantOverridesServerMessage.SessionCreated => "session.created",
                AssistantOverridesServerMessage.SessionDeleted => "session.deleted",
                AssistantOverridesServerMessage.SessionUpdated => "session.updated",
                AssistantOverridesServerMessage.SpeechUpdate => "speech-update",
                AssistantOverridesServerMessage.StatusUpdate => "status-update",
                AssistantOverridesServerMessage.ToolCalls => "tool-calls",
                AssistantOverridesServerMessage.Transcript => "transcript",
                AssistantOverridesServerMessage.TranscripttranscriptType__final_ => "transcript[transcriptType=\"final\"]",
                AssistantOverridesServerMessage.TransferDestinationRequest => "transfer-destination-request",
                AssistantOverridesServerMessage.TransferUpdate => "transfer-update",
                AssistantOverridesServerMessage.UserInterrupted => "user-interrupted",
                AssistantOverridesServerMessage.VoiceInput => "voice-input",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AssistantOverridesServerMessage? ToEnum(string value)
        {
            return value switch
            {
                "assistant.speechStarted" => AssistantOverridesServerMessage.AssistantSpeechStarted,
                "assistant.started" => AssistantOverridesServerMessage.AssistantStarted,
                "call.artifact.upload" => AssistantOverridesServerMessage.CallArtifactUpload,
                "call.delete.failed" => AssistantOverridesServerMessage.CallDeleteFailed,
                "call.deleted" => AssistantOverridesServerMessage.CallDeleted,
                "chat.created" => AssistantOverridesServerMessage.ChatCreated,
                "chat.deleted" => AssistantOverridesServerMessage.ChatDeleted,
                "conversation-update" => AssistantOverridesServerMessage.ConversationUpdate,
                "end-of-call-report" => AssistantOverridesServerMessage.EndOfCallReport,
                "function-call" => AssistantOverridesServerMessage.FunctionCall,
                "handoff-destination-request" => AssistantOverridesServerMessage.HandoffDestinationRequest,
                "hang" => AssistantOverridesServerMessage.Hang,
                "language-change-detected" => AssistantOverridesServerMessage.LanguageChangeDetected,
                "language-changed" => AssistantOverridesServerMessage.LanguageChanged,
                "model-output" => AssistantOverridesServerMessage.ModelOutput,
                "phone-call-control" => AssistantOverridesServerMessage.PhoneCallControl,
                "provider.failed" => AssistantOverridesServerMessage.ProviderFailed,
                "session.created" => AssistantOverridesServerMessage.SessionCreated,
                "session.deleted" => AssistantOverridesServerMessage.SessionDeleted,
                "session.updated" => AssistantOverridesServerMessage.SessionUpdated,
                "speech-update" => AssistantOverridesServerMessage.SpeechUpdate,
                "status-update" => AssistantOverridesServerMessage.StatusUpdate,
                "tool-calls" => AssistantOverridesServerMessage.ToolCalls,
                "transcript" => AssistantOverridesServerMessage.Transcript,
                "transcript[transcriptType=\"final\"]" => AssistantOverridesServerMessage.TranscripttranscriptType__final_,
                "transfer-destination-request" => AssistantOverridesServerMessage.TransferDestinationRequest,
                "transfer-update" => AssistantOverridesServerMessage.TransferUpdate,
                "user-interrupted" => AssistantOverridesServerMessage.UserInterrupted,
                "voice-input" => AssistantOverridesServerMessage.VoiceInput,
                _ => null,
            };
        }
    }
}