
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UserMessageMetadata
    {
        /// <summary>
        /// Distinct language codes reported by the transcriber for this message's<br/>
        /// final transcript fragments, in first-reported order. Absent when the<br/>
        /// transcriber did not report a language. Does not include configured defaults.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detectedLanguages")]
        public global::System.Collections.Generic.IList<string>? DetectedLanguages { get; set; }

        /// <summary>
        /// Per-word confidence scores from the transcriber. After consecutive<br/>
        /// transcript fragments are merged into one message the list covers the whole<br/>
        /// merged message, or is absent when any fragment lacked word scores.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wordLevelConfidence")]
        public global::System.Collections.Generic.IList<global::Vapi.TranscriptWordConfidence>? WordLevelConfidence { get; set; }

        /// <summary>
        /// Marks a message injected out-of-band rather than produced by the<br/>
        /// transcriber (e.g. an inbound SMS relayed into the conversation).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// The channel or address the out-of-band message arrived from (e.g. the<br/>
        /// sender's phone number for an SMS).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// Marks a completed keypad entry (`User's Keypad Entry: &lt;digits&gt;`) when<br/>
        /// `keypadInputPlan.triggerResponseEnabled` is `false`. Tagged entries stay<br/>
        /// separate in transcripts and in OpenAI-format message history. Anthropic,<br/>
        /// Google, Mistral, and Perplexity use a newline between the entry and adjacent<br/>
        /// speech when they share a turn. Workflow conversation nodes and smart<br/>
        /// endpointing use the latest speech without the tagged entry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keypadEntry")]
        public bool? KeypadEntry { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserMessageMetadata" /> class.
        /// </summary>
        /// <param name="detectedLanguages">
        /// Distinct language codes reported by the transcriber for this message's<br/>
        /// final transcript fragments, in first-reported order. Absent when the<br/>
        /// transcriber did not report a language. Does not include configured defaults.
        /// </param>
        /// <param name="wordLevelConfidence">
        /// Per-word confidence scores from the transcriber. After consecutive<br/>
        /// transcript fragments are merged into one message the list covers the whole<br/>
        /// merged message, or is absent when any fragment lacked word scores.
        /// </param>
        /// <param name="type">
        /// Marks a message injected out-of-band rather than produced by the<br/>
        /// transcriber (e.g. an inbound SMS relayed into the conversation).
        /// </param>
        /// <param name="source">
        /// The channel or address the out-of-band message arrived from (e.g. the<br/>
        /// sender's phone number for an SMS).
        /// </param>
        /// <param name="keypadEntry">
        /// Marks a completed keypad entry (`User's Keypad Entry: &lt;digits&gt;`) when<br/>
        /// `keypadInputPlan.triggerResponseEnabled` is `false`. Tagged entries stay<br/>
        /// separate in transcripts and in OpenAI-format message history. Anthropic,<br/>
        /// Google, Mistral, and Perplexity use a newline between the entry and adjacent<br/>
        /// speech when they share a turn. Workflow conversation nodes and smart<br/>
        /// endpointing use the latest speech without the tagged entry.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserMessageMetadata(
            global::System.Collections.Generic.IList<string>? detectedLanguages,
            global::System.Collections.Generic.IList<global::Vapi.TranscriptWordConfidence>? wordLevelConfidence,
            string? type,
            string? source,
            bool? keypadEntry)
        {
            this.DetectedLanguages = detectedLanguages;
            this.WordLevelConfidence = wordLevelConfidence;
            this.Type = type;
            this.Source = source;
            this.KeypadEntry = keypadEntry;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserMessageMetadata" /> class.
        /// </summary>
        public UserMessageMetadata()
        {
        }

    }
}