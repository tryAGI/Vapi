
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServerMessageTranscript
    {
        /// <summary>
        /// This is the phone number that the message is associated with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phoneNumber")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.CreateByoPhoneNumberDTO, global::Vapi.CreateTwilioPhoneNumberDTO, global::Vapi.CreateVonagePhoneNumberDTO, global::Vapi.CreateVapiPhoneNumberDTO, global::Vapi.CreateTelnyxPhoneNumberDTO>))]
        public global::Vapi.OneOf<global::Vapi.CreateByoPhoneNumberDTO, global::Vapi.CreateTwilioPhoneNumberDTO, global::Vapi.CreateVonagePhoneNumberDTO, global::Vapi.CreateVapiPhoneNumberDTO, global::Vapi.CreateTelnyxPhoneNumberDTO>? PhoneNumber { get; set; }

        /// <summary>
        /// This is the version label (e.g. `v3`) of the assistant the call was<br/>
        /// configured with. `null` for inline assistants, squad/workflow calls,<br/>
        /// pre-resolution assistant-request messages, and orgs not on<br/>
        /// assistant versioning.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantVersion")]
        public string? AssistantVersion { get; set; }

        /// <summary>
        /// This is the type of the message. "transcript" is sent as transcriber outputs partial or final transcript.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ServerMessageTranscriptTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.ServerMessageTranscriptType Type { get; set; }

        /// <summary>
        /// Distinct language codes reported by the transcriber for a final caller<br/>
        /// transcript, in first-reported order. Absent if the transcriber did not<br/>
        /// report a language. Does not include configured defaults.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detectedLanguages")]
        public global::System.Collections.Generic.IList<string>? DetectedLanguages { get; set; }

        /// <summary>
        /// This is the timestamp of the message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        public double? Timestamp { get; set; }

        /// <summary>
        /// This is a live version of the `call.artifact`.<br/>
        /// This matches what is stored on `call.artifact` after the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("artifact")]
        public global::Vapi.Artifact? Artifact { get; set; }

        /// <summary>
        /// This is the assistant that the message is associated with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistant")]
        public global::Vapi.CreateAssistantDTO? Assistant { get; set; }

        /// <summary>
        /// This is the customer that the message is associated with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customer")]
        public global::Vapi.CreateCustomerDTO? Customer { get; set; }

        /// <summary>
        /// This is the call that the message is associated with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call")]
        public global::Vapi.Call? Call { get; set; }

        /// <summary>
        /// This is the chat object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chat")]
        public global::Vapi.Chat? Chat { get; set; }

        /// <summary>
        /// This is the role for which the transcript is for.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ServerMessageTranscriptRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.ServerMessageTranscriptRole Role { get; set; }

        /// <summary>
        /// This is the type of the transcript.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcriptType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ServerMessageTranscriptTranscriptTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vapi.ServerMessageTranscriptTranscriptType TranscriptType { get; set; }

        /// <summary>
        /// This is the transcript content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Transcript { get; set; }

        /// <summary>
        /// The assistant was interrupted. Some of this text may not have been played.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interrupted")]
        public bool? Interrupted { get; set; }

        /// <summary>
        /// The ID of the assistant that produced this transcript. Present on<br/>
        /// assistant-role events when an active assistant ID is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantId")]
        public string? AssistantId { get; set; }

        /// <summary>
        /// The name of the assistant that produced this transcript. Present on<br/>
        /// assistant-role events when an active assistant name is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantName")]
        public string? AssistantName { get; set; }

        /// <summary>
        /// Indicates if the transcript was filtered for security reasons.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isFiltered")]
        public bool? IsFiltered { get; set; }

        /// <summary>
        /// List of detected security threats if the transcript was filtered.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detectedThreats")]
        public global::System.Collections.Generic.IList<string>? DetectedThreats { get; set; }

        /// <summary>
        /// The original transcript before filtering (only included if content was filtered).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("originalTranscript")]
        public string? OriginalTranscript { get; set; }

        /// <summary>
        /// The transcriber's confidence score for this transcript, in [0, 1]. Only<br/>
        /// ever set alongside `confidenceSource` — see there for why an unmarked<br/>
        /// score is never included. Set only on final user-role transcripts: each<br/>
        /// live message carries the score of the one fragment it was built from, and<br/>
        /// `artifact.messages` agrees with it per fragment. A stored message built<br/>
        /// from several consecutive fragments reports the minimum across them as<br/>
        /// 'derived', so it can differ from the individual live messages that fed<br/>
        /// it. Partials never carry a score, because nothing stored exists for a<br/>
        /// partial's score to agree with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        public double? Confidence { get; set; }

        /// <summary>
        /// Whether `confidence` came directly from the transcriber ('provider') or<br/>
        /// was computed by Vapi ('derived').<br/>
        /// 'derived' means Vapi computed the score from the transcriber's per-word<br/>
        /// scores; the exact aggregation is provider-specific (an average, a median<br/>
        /// or a minimum, depending on the transcriber).<br/>
        /// Absent means no trustworthy score was available for this transcript:<br/>
        /// either the transcriber does not report one, or the value it reported was<br/>
        /// invalid and was dropped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidenceSource")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vapi.JsonConverters.ServerMessageTranscriptConfidenceSourceJsonConverter))]
        public global::Vapi.ServerMessageTranscriptConfidenceSource? ConfidenceSource { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerMessageTranscript" /> class.
        /// </summary>
        /// <param name="type">
        /// This is the type of the message. "transcript" is sent as transcriber outputs partial or final transcript.
        /// </param>
        /// <param name="role">
        /// This is the role for which the transcript is for.
        /// </param>
        /// <param name="transcriptType">
        /// This is the type of the transcript.
        /// </param>
        /// <param name="transcript">
        /// This is the transcript content.
        /// </param>
        /// <param name="phoneNumber">
        /// This is the phone number that the message is associated with.
        /// </param>
        /// <param name="assistantVersion">
        /// This is the version label (e.g. `v3`) of the assistant the call was<br/>
        /// configured with. `null` for inline assistants, squad/workflow calls,<br/>
        /// pre-resolution assistant-request messages, and orgs not on<br/>
        /// assistant versioning.
        /// </param>
        /// <param name="detectedLanguages">
        /// Distinct language codes reported by the transcriber for a final caller<br/>
        /// transcript, in first-reported order. Absent if the transcriber did not<br/>
        /// report a language. Does not include configured defaults.
        /// </param>
        /// <param name="timestamp">
        /// This is the timestamp of the message.
        /// </param>
        /// <param name="artifact">
        /// This is a live version of the `call.artifact`.<br/>
        /// This matches what is stored on `call.artifact` after the call.
        /// </param>
        /// <param name="assistant">
        /// This is the assistant that the message is associated with.
        /// </param>
        /// <param name="customer">
        /// This is the customer that the message is associated with.
        /// </param>
        /// <param name="call">
        /// This is the call that the message is associated with.
        /// </param>
        /// <param name="chat">
        /// This is the chat object.
        /// </param>
        /// <param name="interrupted">
        /// The assistant was interrupted. Some of this text may not have been played.
        /// </param>
        /// <param name="assistantId">
        /// The ID of the assistant that produced this transcript. Present on<br/>
        /// assistant-role events when an active assistant ID is available.
        /// </param>
        /// <param name="assistantName">
        /// The name of the assistant that produced this transcript. Present on<br/>
        /// assistant-role events when an active assistant name is available.
        /// </param>
        /// <param name="isFiltered">
        /// Indicates if the transcript was filtered for security reasons.
        /// </param>
        /// <param name="detectedThreats">
        /// List of detected security threats if the transcript was filtered.
        /// </param>
        /// <param name="originalTranscript">
        /// The original transcript before filtering (only included if content was filtered).
        /// </param>
        /// <param name="confidence">
        /// The transcriber's confidence score for this transcript, in [0, 1]. Only<br/>
        /// ever set alongside `confidenceSource` — see there for why an unmarked<br/>
        /// score is never included. Set only on final user-role transcripts: each<br/>
        /// live message carries the score of the one fragment it was built from, and<br/>
        /// `artifact.messages` agrees with it per fragment. A stored message built<br/>
        /// from several consecutive fragments reports the minimum across them as<br/>
        /// 'derived', so it can differ from the individual live messages that fed<br/>
        /// it. Partials never carry a score, because nothing stored exists for a<br/>
        /// partial's score to agree with.
        /// </param>
        /// <param name="confidenceSource">
        /// Whether `confidence` came directly from the transcriber ('provider') or<br/>
        /// was computed by Vapi ('derived').<br/>
        /// 'derived' means Vapi computed the score from the transcriber's per-word<br/>
        /// scores; the exact aggregation is provider-specific (an average, a median<br/>
        /// or a minimum, depending on the transcriber).<br/>
        /// Absent means no trustworthy score was available for this transcript:<br/>
        /// either the transcriber does not report one, or the value it reported was<br/>
        /// invalid and was dropped.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServerMessageTranscript(
            global::Vapi.ServerMessageTranscriptType type,
            global::Vapi.ServerMessageTranscriptRole role,
            global::Vapi.ServerMessageTranscriptTranscriptType transcriptType,
            string transcript,
            global::Vapi.OneOf<global::Vapi.CreateByoPhoneNumberDTO, global::Vapi.CreateTwilioPhoneNumberDTO, global::Vapi.CreateVonagePhoneNumberDTO, global::Vapi.CreateVapiPhoneNumberDTO, global::Vapi.CreateTelnyxPhoneNumberDTO>? phoneNumber,
            string? assistantVersion,
            global::System.Collections.Generic.IList<string>? detectedLanguages,
            double? timestamp,
            global::Vapi.Artifact? artifact,
            global::Vapi.CreateAssistantDTO? assistant,
            global::Vapi.CreateCustomerDTO? customer,
            global::Vapi.Call? call,
            global::Vapi.Chat? chat,
            bool? interrupted,
            string? assistantId,
            string? assistantName,
            bool? isFiltered,
            global::System.Collections.Generic.IList<string>? detectedThreats,
            string? originalTranscript,
            double? confidence,
            global::Vapi.ServerMessageTranscriptConfidenceSource? confidenceSource)
        {
            this.PhoneNumber = phoneNumber;
            this.AssistantVersion = assistantVersion;
            this.Type = type;
            this.DetectedLanguages = detectedLanguages;
            this.Timestamp = timestamp;
            this.Artifact = artifact;
            this.Assistant = assistant;
            this.Customer = customer;
            this.Call = call;
            this.Chat = chat;
            this.Role = role;
            this.TranscriptType = transcriptType;
            this.Transcript = transcript ?? throw new global::System.ArgumentNullException(nameof(transcript));
            this.Interrupted = interrupted;
            this.AssistantId = assistantId;
            this.AssistantName = assistantName;
            this.IsFiltered = isFiltered;
            this.DetectedThreats = detectedThreats;
            this.OriginalTranscript = originalTranscript;
            this.Confidence = confidence;
            this.ConfidenceSource = confidenceSource;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerMessageTranscript" /> class.
        /// </summary>
        public ServerMessageTranscript()
        {
        }

    }
}