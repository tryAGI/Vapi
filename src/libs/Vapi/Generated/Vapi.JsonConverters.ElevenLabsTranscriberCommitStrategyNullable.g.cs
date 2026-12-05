#nullable enable

namespace Vapi.JsonConverters
{
    /// <inheritdoc />
    public sealed class ElevenLabsTranscriberCommitStrategyNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vapi.ElevenLabsTranscriberCommitStrategy?>
    {
        /// <inheritdoc />
        public override global::Vapi.ElevenLabsTranscriberCommitStrategy? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Vapi.ElevenLabsTranscriberCommitStrategyExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vapi.ElevenLabsTranscriberCommitStrategy)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vapi.ElevenLabsTranscriberCommitStrategy?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vapi.ElevenLabsTranscriberCommitStrategy? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vapi.ElevenLabsTranscriberCommitStrategyExtensions.ToValueString(value.Value));
            }
        }
    }
}
