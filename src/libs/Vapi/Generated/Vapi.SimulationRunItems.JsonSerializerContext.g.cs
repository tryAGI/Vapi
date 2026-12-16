
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BackoffPlan))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BackoffPlanType), TypeInfoPropertyName = "BackoffPlanType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.Server))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JsonSchema))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JsonSchemaType), TypeInfoPropertyName = "JsonSchemaType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Vapi.JsonSchema>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JsonSchemaFormat), TypeInfoPropertyName = "JsonSchemaFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PaginationMeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PaginationMetaSortOrder), TypeInfoPropertyName = "PaginationMetaSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookInclude))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookWebhookAction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookWebhookActionType), TypeInfoPropertyName = "SimulationHookWebhookActionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookCallStarted))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookCallStartedOn), TypeInfoPropertyName = "SimulationHookCallStartedOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.SimulationHookWebhookAction>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookCallEnded))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookCallEndedOn), TypeInfoPropertyName = "SimulationHookCallEndedOn2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<double?, string, bool?>), TypeInfoPropertyName = "OneOfDoubleStringBoolean2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>), TypeInfoPropertyName = "OneOfSimulationHookCallStartedSimulationHookCallEnded2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunTransportConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunTransportConfigurationProvider), TypeInfoPropertyName = "SimulationRunTransportConfigurationProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemCallMonitor))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemCallMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.StructuredOutputEvaluationResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.StructuredOutputEvaluationResultComparator), TypeInfoPropertyName = "StructuredOutputEvaluationResultComparator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LatencyMetrics))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LatencyEvaluationResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LatencyEvaluationResultMetric), TypeInfoPropertyName = "LatencyEvaluationResultMetric2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LatencyEvaluationResultAggregation), TypeInfoPropertyName = "LatencyEvaluationResultAggregation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptKeyValueResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptKeyValueResultVerdict), TypeInfoPropertyName = "TranscriptKeyValueResultVerdict2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptMetricEvaluationResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptMetricEvaluationResultMetric), TypeInfoPropertyName = "TranscriptMetricEvaluationResultMetric2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptMetricEvaluationResultComparator), TypeInfoPropertyName = "TranscriptMetricEvaluationResultComparator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptEvaluationResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.TranscriptKeyValueResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.TranscriptMetricEvaluationResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemResults))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Vapi.SimulationRunItemResultsStructuredOutputs2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemResultsStructuredOutputs2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Vapi.SimulationRunItemResultsSkippedStructuredOutputs2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemResultsSkippedStructuredOutputs2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemResultsSkippedStructuredOutputsReason), TypeInfoPropertyName = "SimulationRunItemResultsSkippedStructuredOutputsReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.StructuredOutputEvaluationResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.LatencyEvaluationResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemImprovementSuggestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemImprovements))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.SimulationRunItemImprovementSuggestion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemStatus), TypeInfoPropertyName = "SimulationRunItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemsPaginatedResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.SimulationRunItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunControllerFindItemsStatus), TypeInfoPropertyName = "SimulationRunControllerFindItemsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunControllerFindItemsSortOrder), TypeInfoPropertyName = "SimulationRunControllerFindItemsSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunControllerFindItemsSortBy), TypeInfoPropertyName = "SimulationRunControllerFindItemsSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::System.Collections.Generic.IList<global::Vapi.SimulationRunItem>, global::Vapi.SimulationRunItemsPaginatedResponse>), TypeInfoPropertyName = "OneOfIListSimulationRunItemSimulationRunItemsPaginatedResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BackoffPlanType?), TypeInfoPropertyName = "NullableBackoffPlanType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JsonSchemaType?), TypeInfoPropertyName = "NullableJsonSchemaType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JsonSchemaFormat?), TypeInfoPropertyName = "NullableJsonSchemaFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PaginationMetaSortOrder?), TypeInfoPropertyName = "NullablePaginationMetaSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookWebhookActionType?), TypeInfoPropertyName = "NullableSimulationHookWebhookActionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookCallStartedOn?), TypeInfoPropertyName = "NullableSimulationHookCallStartedOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationHookCallEndedOn?), TypeInfoPropertyName = "NullableSimulationHookCallEndedOn2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<double?, string, bool?>?), TypeInfoPropertyName = "NullableOneOfDoubleStringBoolean2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>?), TypeInfoPropertyName = "NullableOneOfSimulationHookCallStartedSimulationHookCallEnded2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunTransportConfigurationProvider?), TypeInfoPropertyName = "NullableSimulationRunTransportConfigurationProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.StructuredOutputEvaluationResultComparator?), TypeInfoPropertyName = "NullableStructuredOutputEvaluationResultComparator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LatencyEvaluationResultMetric?), TypeInfoPropertyName = "NullableLatencyEvaluationResultMetric2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LatencyEvaluationResultAggregation?), TypeInfoPropertyName = "NullableLatencyEvaluationResultAggregation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptKeyValueResultVerdict?), TypeInfoPropertyName = "NullableTranscriptKeyValueResultVerdict2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptMetricEvaluationResultMetric?), TypeInfoPropertyName = "NullableTranscriptMetricEvaluationResultMetric2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TranscriptMetricEvaluationResultComparator?), TypeInfoPropertyName = "NullableTranscriptMetricEvaluationResultComparator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemResultsSkippedStructuredOutputsReason?), TypeInfoPropertyName = "NullableSimulationRunItemResultsSkippedStructuredOutputsReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunItemStatus?), TypeInfoPropertyName = "NullableSimulationRunItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunControllerFindItemsStatus?), TypeInfoPropertyName = "NullableSimulationRunControllerFindItemsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunControllerFindItemsSortOrder?), TypeInfoPropertyName = "NullableSimulationRunControllerFindItemsSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.SimulationRunControllerFindItemsSortBy?), TypeInfoPropertyName = "NullableSimulationRunControllerFindItemsSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::System.Collections.Generic.IList<global::Vapi.SimulationRunItem>, global::Vapi.SimulationRunItemsPaginatedResponse>?), TypeInfoPropertyName = "NullableOneOfIListSimulationRunItemSimulationRunItemsPaginatedResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.SimulationHookWebhookAction>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.TranscriptKeyValueResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.TranscriptMetricEvaluationResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.StructuredOutputEvaluationResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.LatencyEvaluationResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.SimulationRunItemImprovementSuggestion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.SimulationRunItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::System.Collections.Generic.List<global::Vapi.SimulationRunItem>, global::Vapi.SimulationRunItemsPaginatedResponse>))]
    internal sealed partial class SimulationRunItemsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SimulationRunItemsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static SimulationRunItemsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private SimulationRunItemsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, double?, bool?, object, byte[]>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            #pragma warning restore CS0618
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::Vapi.JsonSchema>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::Vapi.JsonSchema>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::Vapi.JsonSchema>());
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, double?, bool?, object, byte[]>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<double?, string, bool?>());
            #pragma warning restore CS0618
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>());
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<double?, string, bool?>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<double?, string, bool?>());
            #pragma warning restore CS0618
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>());
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, double?>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            #pragma warning restore CS0618
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::System.Collections.Generic.IList<global::Vapi.SimulationRunItem>, global::Vapi.SimulationRunItemsPaginatedResponse>());
            options.Converters.Add(new global::Vapi.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Vapi.BackoffPlanType)

                    || typeToConvert == typeof(global::Vapi.BackoffPlanType?)

                    || typeToConvert == typeof(global::Vapi.JsonSchemaType)

                    || typeToConvert == typeof(global::Vapi.JsonSchemaType?)

                    || typeToConvert == typeof(global::Vapi.JsonSchemaFormat)

                    || typeToConvert == typeof(global::Vapi.JsonSchemaFormat?)

                    || typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder)

                    || typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder?)

                    || typeToConvert == typeof(global::Vapi.SimulationHookWebhookActionType)

                    || typeToConvert == typeof(global::Vapi.SimulationHookWebhookActionType?)

                    || typeToConvert == typeof(global::Vapi.SimulationHookCallStartedOn)

                    || typeToConvert == typeof(global::Vapi.SimulationHookCallStartedOn?)

                    || typeToConvert == typeof(global::Vapi.SimulationHookCallEndedOn)

                    || typeToConvert == typeof(global::Vapi.SimulationHookCallEndedOn?)

                    || typeToConvert == typeof(global::Vapi.SimulationRunTransportConfigurationProvider)

                    || typeToConvert == typeof(global::Vapi.SimulationRunTransportConfigurationProvider?)

                    || typeToConvert == typeof(global::Vapi.StructuredOutputEvaluationResultComparator)

                    || typeToConvert == typeof(global::Vapi.StructuredOutputEvaluationResultComparator?)

                    || typeToConvert == typeof(global::Vapi.LatencyEvaluationResultMetric)

                    || typeToConvert == typeof(global::Vapi.LatencyEvaluationResultMetric?)

                    || typeToConvert == typeof(global::Vapi.LatencyEvaluationResultAggregation)

                    || typeToConvert == typeof(global::Vapi.LatencyEvaluationResultAggregation?)

                    || typeToConvert == typeof(global::Vapi.TranscriptKeyValueResultVerdict)

                    || typeToConvert == typeof(global::Vapi.TranscriptKeyValueResultVerdict?)

                    || typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultMetric)

                    || typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultMetric?)

                    || typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultComparator)

                    || typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultComparator?)

                    || typeToConvert == typeof(global::Vapi.SimulationRunItemResultsSkippedStructuredOutputsReason)

                    || typeToConvert == typeof(global::Vapi.SimulationRunItemResultsSkippedStructuredOutputsReason?)

                    || typeToConvert == typeof(global::Vapi.SimulationRunItemStatus)

                    || typeToConvert == typeof(global::Vapi.SimulationRunItemStatus?)

                    || typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsStatus)

                    || typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsStatus?)

                    || typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortOrder)

                    || typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortOrder?)

                    || typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortBy)

                    || typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortBy?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Vapi.BackoffPlanType))
                {
                    return new global::Vapi.JsonConverters.BackoffPlanTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.BackoffPlanType?))
                {
                    return new global::Vapi.JsonConverters.BackoffPlanTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JsonSchemaType))
                {
                    return new global::Vapi.JsonConverters.JsonSchemaTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JsonSchemaType?))
                {
                    return new global::Vapi.JsonConverters.JsonSchemaTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JsonSchemaFormat))
                {
                    return new global::Vapi.JsonConverters.JsonSchemaFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JsonSchemaFormat?))
                {
                    return new global::Vapi.JsonConverters.JsonSchemaFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder))
                {
                    return new global::Vapi.JsonConverters.PaginationMetaSortOrderJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder?))
                {
                    return new global::Vapi.JsonConverters.PaginationMetaSortOrderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationHookWebhookActionType))
                {
                    return new global::Vapi.JsonConverters.SimulationHookWebhookActionTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationHookWebhookActionType?))
                {
                    return new global::Vapi.JsonConverters.SimulationHookWebhookActionTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationHookCallStartedOn))
                {
                    return new global::Vapi.JsonConverters.SimulationHookCallStartedOnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationHookCallStartedOn?))
                {
                    return new global::Vapi.JsonConverters.SimulationHookCallStartedOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationHookCallEndedOn))
                {
                    return new global::Vapi.JsonConverters.SimulationHookCallEndedOnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationHookCallEndedOn?))
                {
                    return new global::Vapi.JsonConverters.SimulationHookCallEndedOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunTransportConfigurationProvider))
                {
                    return new global::Vapi.JsonConverters.SimulationRunTransportConfigurationProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunTransportConfigurationProvider?))
                {
                    return new global::Vapi.JsonConverters.SimulationRunTransportConfigurationProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.StructuredOutputEvaluationResultComparator))
                {
                    return new global::Vapi.JsonConverters.StructuredOutputEvaluationResultComparatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.StructuredOutputEvaluationResultComparator?))
                {
                    return new global::Vapi.JsonConverters.StructuredOutputEvaluationResultComparatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LatencyEvaluationResultMetric))
                {
                    return new global::Vapi.JsonConverters.LatencyEvaluationResultMetricJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LatencyEvaluationResultMetric?))
                {
                    return new global::Vapi.JsonConverters.LatencyEvaluationResultMetricNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LatencyEvaluationResultAggregation))
                {
                    return new global::Vapi.JsonConverters.LatencyEvaluationResultAggregationJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LatencyEvaluationResultAggregation?))
                {
                    return new global::Vapi.JsonConverters.LatencyEvaluationResultAggregationNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TranscriptKeyValueResultVerdict))
                {
                    return new global::Vapi.JsonConverters.TranscriptKeyValueResultVerdictJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TranscriptKeyValueResultVerdict?))
                {
                    return new global::Vapi.JsonConverters.TranscriptKeyValueResultVerdictNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultMetric))
                {
                    return new global::Vapi.JsonConverters.TranscriptMetricEvaluationResultMetricJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultMetric?))
                {
                    return new global::Vapi.JsonConverters.TranscriptMetricEvaluationResultMetricNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultComparator))
                {
                    return new global::Vapi.JsonConverters.TranscriptMetricEvaluationResultComparatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TranscriptMetricEvaluationResultComparator?))
                {
                    return new global::Vapi.JsonConverters.TranscriptMetricEvaluationResultComparatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunItemResultsSkippedStructuredOutputsReason))
                {
                    return new global::Vapi.JsonConverters.SimulationRunItemResultsSkippedStructuredOutputsReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunItemResultsSkippedStructuredOutputsReason?))
                {
                    return new global::Vapi.JsonConverters.SimulationRunItemResultsSkippedStructuredOutputsReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunItemStatus))
                {
                    return new global::Vapi.JsonConverters.SimulationRunItemStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunItemStatus?))
                {
                    return new global::Vapi.JsonConverters.SimulationRunItemStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsStatus))
                {
                    return new global::Vapi.JsonConverters.SimulationRunControllerFindItemsStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsStatus?))
                {
                    return new global::Vapi.JsonConverters.SimulationRunControllerFindItemsStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortOrder))
                {
                    return new global::Vapi.JsonConverters.SimulationRunControllerFindItemsSortOrderJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortOrder?))
                {
                    return new global::Vapi.JsonConverters.SimulationRunControllerFindItemsSortOrderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortBy))
                {
                    return new global::Vapi.JsonConverters.SimulationRunControllerFindItemsSortByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.SimulationRunControllerFindItemsSortBy?))
                {
                    return new global::Vapi.JsonConverters.SimulationRunControllerFindItemsSortByNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new SimulationRunItemsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}