
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BotMessage
    {
        /// <summary>
        /// The role of the bot in the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Role { get; set; }

        /// <summary>
        /// The message content from the bot.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// The assistant was interrupted. Some of this text may not have been played.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interrupted")]
        public bool? Interrupted { get; set; }

        /// <summary>
        /// The timestamp when the message was sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Time { get; set; }

        /// <summary>
        /// The timestamp when the message ended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EndTime { get; set; }

        /// <summary>
        /// The number of seconds from the start of the conversation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secondsFromStart")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SecondsFromStart { get; set; }

        /// <summary>
        /// The source of the message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// The duration of the message in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        public double? Duration { get; set; }

        /// <summary>
        /// The name of the assistant that produced this message. In a squad or<br/>
        /// handoff call this is the specific sub-agent active when the message was<br/>
        /// spoken, letting the transcript label each message by speaker.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantName")]
        public string? AssistantName { get; set; }

        /// <summary>
        /// The ID of the assistant that produced this message. Stable reference for<br/>
        /// the assistant named in `assistantName`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assistantId")]
        public string? AssistantId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BotMessage" /> class.
        /// </summary>
        /// <param name="role">
        /// The role of the bot in the conversation.
        /// </param>
        /// <param name="message">
        /// The message content from the bot.
        /// </param>
        /// <param name="time">
        /// The timestamp when the message was sent.
        /// </param>
        /// <param name="endTime">
        /// The timestamp when the message ended.
        /// </param>
        /// <param name="secondsFromStart">
        /// The number of seconds from the start of the conversation.
        /// </param>
        /// <param name="interrupted">
        /// The assistant was interrupted. Some of this text may not have been played.
        /// </param>
        /// <param name="source">
        /// The source of the message.
        /// </param>
        /// <param name="duration">
        /// The duration of the message in seconds.
        /// </param>
        /// <param name="assistantName">
        /// The name of the assistant that produced this message. In a squad or<br/>
        /// handoff call this is the specific sub-agent active when the message was<br/>
        /// spoken, letting the transcript label each message by speaker.
        /// </param>
        /// <param name="assistantId">
        /// The ID of the assistant that produced this message. Stable reference for<br/>
        /// the assistant named in `assistantName`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BotMessage(
            string role,
            string message,
            double time,
            double endTime,
            double secondsFromStart,
            bool? interrupted,
            string? source,
            double? duration,
            string? assistantName,
            string? assistantId)
        {
            this.Role = role ?? throw new global::System.ArgumentNullException(nameof(role));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Interrupted = interrupted;
            this.Time = time;
            this.EndTime = endTime;
            this.SecondsFromStart = secondsFromStart;
            this.Source = source;
            this.Duration = duration;
            this.AssistantName = assistantName;
            this.AssistantId = assistantId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BotMessage" /> class.
        /// </summary>
        public BotMessage()
        {
        }

    }
}