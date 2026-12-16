
#nullable enable

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>>), TypeInfoPropertyName = "JSONQueryOnEventsTable_2fe08885d7d10f9c")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>), TypeInfoPropertyName = "JSONQueryOnEventsTable_453699d266424d39")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.FilterStringTypeColumnOnCallTable, global::Vapi.FilterStringArrayTypeColumnOnCallTable, global::Vapi.FilterNumberTypeColumnOnCallTable, global::Vapi.FilterNumberArrayTypeColumnOnCallTable, global::Vapi.FilterDateTypeColumnOnCallTable, global::Vapi.FilterStructuredOutputColumnOnCallTable>>), TypeInfoPropertyName = "FilterStructuredOutputColumnOnCallTable_0d76f408775bd34b")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.FilterStringTypeColumnOnCallTable, global::Vapi.FilterStringArrayTypeColumnOnCallTable, global::Vapi.FilterNumberTypeColumnOnCallTable, global::Vapi.FilterNumberArrayTypeColumnOnCallTable, global::Vapi.FilterDateTypeColumnOnCallTable, global::Vapi.FilterStructuredOutputColumnOnCallTable>), TypeInfoPropertyName = "FilterStructuredOutputColumnOnCallTable_813092fb06040e41")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>?), TypeInfoPropertyName = "JSONQueryOnEventsTable_97241b02b5168e34")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.FilterStringTypeColumnOnCallTable, global::Vapi.FilterStringArrayTypeColumnOnCallTable, global::Vapi.FilterNumberTypeColumnOnCallTable, global::Vapi.FilterNumberArrayTypeColumnOnCallTable, global::Vapi.FilterDateTypeColumnOnCallTable, global::Vapi.FilterStructuredOutputColumnOnCallTable>?), TypeInfoPropertyName = "FilterStructuredOutputColumnOnCallTable_3479911d02befc1c")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>>), TypeInfoPropertyName = "JSONQueryOnEventsTable_571f39493ce546d0")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.FilterStringTypeColumnOnCallTable, global::Vapi.FilterStringArrayTypeColumnOnCallTable, global::Vapi.FilterNumberTypeColumnOnCallTable, global::Vapi.FilterNumberArrayTypeColumnOnCallTable, global::Vapi.FilterDateTypeColumnOnCallTable, global::Vapi.FilterStructuredOutputColumnOnCallTable>>), TypeInfoPropertyName = "FilterStructuredOutputColumnOnCallTable_514172078c50ed6e")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PaginationMeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PaginationMetaSortOrder), TypeInfoPropertyName = "PaginationMetaSortOrder2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<double>))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BarInsightMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightTimeRangeWithStep))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightTimeRangeWithStepStep), TypeInfoPropertyName = "InsightTimeRangeWithStepStep2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BarInsight))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BarInsightType), TypeInfoPropertyName = "BarInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.InsightFormula>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightFormula))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BarInsightGroupBy), TypeInfoPropertyName = "BarInsightGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightTimeRange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PieInsight))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PieInsightType), TypeInfoPropertyName = "PieInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PieInsightGroupBy), TypeInfoPropertyName = "PieInsightGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LineInsightMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LineInsight))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LineInsightType), TypeInfoPropertyName = "LineInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LineInsightGroupBy), TypeInfoPropertyName = "LineInsightGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TextInsight))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TextInsightType), TypeInfoPropertyName = "TextInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateBarInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateBarInsightFromCallTableDTOType), TypeInfoPropertyName = "UpdateBarInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateBarInsightFromCallTableDTOGroupBy), TypeInfoPropertyName = "UpdateBarInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdatePieInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdatePieInsightFromCallTableDTOType), TypeInfoPropertyName = "UpdatePieInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdatePieInsightFromCallTableDTOGroupBy), TypeInfoPropertyName = "UpdatePieInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateLineInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateLineInsightFromCallTableDTOType), TypeInfoPropertyName = "UpdateLineInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateLineInsightFromCallTableDTOGroupBy), TypeInfoPropertyName = "UpdateLineInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateTextInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateTextInsightFromCallTableDTOType), TypeInfoPropertyName = "UpdateTextInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateBarInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateBarInsightFromCallTableDTOType), TypeInfoPropertyName = "CreateBarInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateBarInsightFromCallTableDTOGroupBy), TypeInfoPropertyName = "CreateBarInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreatePieInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreatePieInsightFromCallTableDTOType), TypeInfoPropertyName = "CreatePieInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreatePieInsightFromCallTableDTOGroupBy), TypeInfoPropertyName = "CreatePieInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateLineInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateLineInsightFromCallTableDTOType), TypeInfoPropertyName = "CreateLineInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateLineInsightFromCallTableDTOGroupBy), TypeInfoPropertyName = "CreateLineInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateTextInsightFromCallTableDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateTextInsightFromCallTableDTOType), TypeInfoPropertyName = "CreateTextInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnType), TypeInfoPropertyName = "JSONQueryOnCallTableWithStringTypeColumnType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnTable), TypeInfoPropertyName = "JSONQueryOnCallTableWithStringTypeColumnTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringTypeColumnOnCallTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberTypeColumnOnCallTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterDateTypeColumnOnCallTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStructuredOutputColumnOnCallTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnColumn), TypeInfoPropertyName = "JSONQueryOnCallTableWithStringTypeColumnColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnOperation), TypeInfoPropertyName = "JSONQueryOnCallTableWithStringTypeColumnOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnType), TypeInfoPropertyName = "JSONQueryOnCallTableWithNumberTypeColumnType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnTable), TypeInfoPropertyName = "JSONQueryOnCallTableWithNumberTypeColumnTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnColumn), TypeInfoPropertyName = "JSONQueryOnCallTableWithNumberTypeColumnColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnOperation), TypeInfoPropertyName = "JSONQueryOnCallTableWithNumberTypeColumnOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnType), TypeInfoPropertyName = "JSONQueryOnCallTableWithStructuredOutputColumnType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnTable), TypeInfoPropertyName = "JSONQueryOnCallTableWithStructuredOutputColumnTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnColumn), TypeInfoPropertyName = "JSONQueryOnCallTableWithStructuredOutputColumnColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnOperation), TypeInfoPropertyName = "JSONQueryOnCallTableWithStructuredOutputColumnOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableType), TypeInfoPropertyName = "JSONQueryOnEventsTableType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableTable), TypeInfoPropertyName = "JSONQueryOnEventsTableTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableOn), TypeInfoPropertyName = "JSONQueryOnEventsTableOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableOperation), TypeInfoPropertyName = "JSONQueryOnEventsTableOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>), TypeInfoPropertyName = "OneOfEventsTableStringConditionEventsTableNumberConditionEventsTableBooleanCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableStringCondition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableNumberCondition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableBooleanCondition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringTypeColumnOnCallTableColumn), TypeInfoPropertyName = "FilterStringTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringTypeColumnOnCallTableOperator), TypeInfoPropertyName = "FilterStringTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberTypeColumnOnCallTableColumn), TypeInfoPropertyName = "FilterNumberTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberTypeColumnOnCallTableOperator), TypeInfoPropertyName = "FilterNumberTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterDateTypeColumnOnCallTableColumn), TypeInfoPropertyName = "FilterDateTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterDateTypeColumnOnCallTableOperator), TypeInfoPropertyName = "FilterDateTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableColumn), TypeInfoPropertyName = "FilterStructuredOutputColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableOperator), TypeInfoPropertyName = "FilterStructuredOutputColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableColumn), TypeInfoPropertyName = "FilterStringArrayTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableOperator), TypeInfoPropertyName = "FilterStringArrayTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableColumn), TypeInfoPropertyName = "FilterNumberArrayTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableOperator), TypeInfoPropertyName = "FilterNumberArrayTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableStringConditionOperator), TypeInfoPropertyName = "EventsTableStringConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableNumberConditionOperator), TypeInfoPropertyName = "EventsTableNumberConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableBooleanConditionOperator), TypeInfoPropertyName = "EventsTableBooleanConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightRunFormatPlan))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightRunFormatPlanFormat), TypeInfoPropertyName = "InsightRunFormatPlanFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightRunDTO))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightRunResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.Insight))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightType), TypeInfoPropertyName = "InsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightPaginatedResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Vapi.Insight>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateRequest), TypeInfoPropertyName = "InsightControllerCreateRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateRequestDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateRequestDiscriminatorType), TypeInfoPropertyName = "InsightControllerCreateRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateRequest), TypeInfoPropertyName = "InsightControllerUpdateRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateRequestDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateRequestDiscriminatorType), TypeInfoPropertyName = "InsightControllerUpdateRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerPreviewRequest), TypeInfoPropertyName = "InsightControllerPreviewRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerPreviewRequestDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerPreviewRequestDiscriminatorType), TypeInfoPropertyName = "InsightControllerPreviewRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindAllSortOrder), TypeInfoPropertyName = "InsightControllerFindAllSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindAllSortBy), TypeInfoPropertyName = "InsightControllerFindAllSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateResponse), TypeInfoPropertyName = "InsightControllerCreateResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateResponseDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateResponseDiscriminatorType), TypeInfoPropertyName = "InsightControllerCreateResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateResponse), TypeInfoPropertyName = "InsightControllerUpdateResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateResponseDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateResponseDiscriminatorType), TypeInfoPropertyName = "InsightControllerUpdateResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindOneResponse), TypeInfoPropertyName = "InsightControllerFindOneResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindOneResponseDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindOneResponseDiscriminatorType), TypeInfoPropertyName = "InsightControllerFindOneResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerRemoveResponse), TypeInfoPropertyName = "InsightControllerRemoveResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerRemoveResponseDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerRemoveResponseDiscriminatorType), TypeInfoPropertyName = "InsightControllerRemoveResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PaginationMetaSortOrder?), TypeInfoPropertyName = "NullablePaginationMetaSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightTimeRangeWithStepStep?), TypeInfoPropertyName = "NullableInsightTimeRangeWithStepStep2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BarInsightType?), TypeInfoPropertyName = "NullableBarInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.BarInsightGroupBy?), TypeInfoPropertyName = "NullableBarInsightGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PieInsightType?), TypeInfoPropertyName = "NullablePieInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.PieInsightGroupBy?), TypeInfoPropertyName = "NullablePieInsightGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LineInsightType?), TypeInfoPropertyName = "NullableLineInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.LineInsightGroupBy?), TypeInfoPropertyName = "NullableLineInsightGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.TextInsightType?), TypeInfoPropertyName = "NullableTextInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateBarInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableUpdateBarInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateBarInsightFromCallTableDTOGroupBy?), TypeInfoPropertyName = "NullableUpdateBarInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdatePieInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableUpdatePieInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdatePieInsightFromCallTableDTOGroupBy?), TypeInfoPropertyName = "NullableUpdatePieInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateLineInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableUpdateLineInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateLineInsightFromCallTableDTOGroupBy?), TypeInfoPropertyName = "NullableUpdateLineInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.UpdateTextInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableUpdateTextInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateBarInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableCreateBarInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateBarInsightFromCallTableDTOGroupBy?), TypeInfoPropertyName = "NullableCreateBarInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreatePieInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableCreatePieInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreatePieInsightFromCallTableDTOGroupBy?), TypeInfoPropertyName = "NullableCreatePieInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateLineInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableCreateLineInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateLineInsightFromCallTableDTOGroupBy?), TypeInfoPropertyName = "NullableCreateLineInsightFromCallTableDTOGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.CreateTextInsightFromCallTableDTOType?), TypeInfoPropertyName = "NullableCreateTextInsightFromCallTableDTOType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnType?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStringTypeColumnType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnTable?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStringTypeColumnTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnColumn?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStringTypeColumnColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnOperation?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStringTypeColumnOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnType?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithNumberTypeColumnType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnTable?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithNumberTypeColumnTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnColumn?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithNumberTypeColumnColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnOperation?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithNumberTypeColumnOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnType?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStructuredOutputColumnType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnTable?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStructuredOutputColumnTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnColumn?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStructuredOutputColumnColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnOperation?), TypeInfoPropertyName = "NullableJSONQueryOnCallTableWithStructuredOutputColumnOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableType?), TypeInfoPropertyName = "NullableJSONQueryOnEventsTableType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableTable?), TypeInfoPropertyName = "NullableJSONQueryOnEventsTableTable2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableOn?), TypeInfoPropertyName = "NullableJSONQueryOnEventsTableOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.JSONQueryOnEventsTableOperation?), TypeInfoPropertyName = "NullableJSONQueryOnEventsTableOperation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.OneOf<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>?), TypeInfoPropertyName = "NullableOneOfEventsTableStringConditionEventsTableNumberConditionEventsTableBooleanCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringTypeColumnOnCallTableColumn?), TypeInfoPropertyName = "NullableFilterStringTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringTypeColumnOnCallTableOperator?), TypeInfoPropertyName = "NullableFilterStringTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberTypeColumnOnCallTableColumn?), TypeInfoPropertyName = "NullableFilterNumberTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberTypeColumnOnCallTableOperator?), TypeInfoPropertyName = "NullableFilterNumberTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterDateTypeColumnOnCallTableColumn?), TypeInfoPropertyName = "NullableFilterDateTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterDateTypeColumnOnCallTableOperator?), TypeInfoPropertyName = "NullableFilterDateTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableColumn?), TypeInfoPropertyName = "NullableFilterStructuredOutputColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableOperator?), TypeInfoPropertyName = "NullableFilterStructuredOutputColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableColumn?), TypeInfoPropertyName = "NullableFilterStringArrayTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableOperator?), TypeInfoPropertyName = "NullableFilterStringArrayTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableColumn?), TypeInfoPropertyName = "NullableFilterNumberArrayTypeColumnOnCallTableColumn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableOperator?), TypeInfoPropertyName = "NullableFilterNumberArrayTypeColumnOnCallTableOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableStringConditionOperator?), TypeInfoPropertyName = "NullableEventsTableStringConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableNumberConditionOperator?), TypeInfoPropertyName = "NullableEventsTableNumberConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.EventsTableBooleanConditionOperator?), TypeInfoPropertyName = "NullableEventsTableBooleanConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightRunFormatPlanFormat?), TypeInfoPropertyName = "NullableInsightRunFormatPlanFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightType?), TypeInfoPropertyName = "NullableInsightType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateRequest?), TypeInfoPropertyName = "NullableInsightControllerCreateRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateRequestDiscriminatorType?), TypeInfoPropertyName = "NullableInsightControllerCreateRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateRequest?), TypeInfoPropertyName = "NullableInsightControllerUpdateRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateRequestDiscriminatorType?), TypeInfoPropertyName = "NullableInsightControllerUpdateRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerPreviewRequest?), TypeInfoPropertyName = "NullableInsightControllerPreviewRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerPreviewRequestDiscriminatorType?), TypeInfoPropertyName = "NullableInsightControllerPreviewRequestDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindAllSortOrder?), TypeInfoPropertyName = "NullableInsightControllerFindAllSortOrder2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindAllSortBy?), TypeInfoPropertyName = "NullableInsightControllerFindAllSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateResponse?), TypeInfoPropertyName = "NullableInsightControllerCreateResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerCreateResponseDiscriminatorType?), TypeInfoPropertyName = "NullableInsightControllerCreateResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateResponse?), TypeInfoPropertyName = "NullableInsightControllerUpdateResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerUpdateResponseDiscriminatorType?), TypeInfoPropertyName = "NullableInsightControllerUpdateResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindOneResponse?), TypeInfoPropertyName = "NullableInsightControllerFindOneResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerFindOneResponseDiscriminatorType?), TypeInfoPropertyName = "NullableInsightControllerFindOneResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerRemoveResponse?), TypeInfoPropertyName = "NullableInsightControllerRemoveResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Vapi.InsightControllerRemoveResponseDiscriminatorType?), TypeInfoPropertyName = "NullableInsightControllerRemoveResponseDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<double>))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.InsightFormula>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Vapi.Insight>))]
    internal sealed partial class InsightSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InsightSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static InsightSourceGenerationContext Default { get; } = new(DefaultOptions);

        private InsightSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
            options.Converters.Add(new global::Vapi.JsonConverters.InsightControllerCreateRequestJsonConverter());
            options.Converters.Add(new global::Vapi.JsonConverters.InsightControllerUpdateRequestJsonConverter());
            options.Converters.Add(new global::Vapi.JsonConverters.InsightControllerPreviewRequestJsonConverter());
            options.Converters.Add(new global::Vapi.JsonConverters.InsightControllerCreateResponseJsonConverter());
            options.Converters.Add(new global::Vapi.JsonConverters.InsightControllerUpdateResponseJsonConverter());
            options.Converters.Add(new global::Vapi.JsonConverters.InsightControllerFindOneResponseJsonConverter());
            options.Converters.Add(new global::Vapi.JsonConverters.InsightControllerRemoveResponseJsonConverter());
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, double?, bool?, object, byte[]>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, double?, bool?, object, byte[]>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<double?, string, bool?>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<double?, string, bool?>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<double?, string, bool?>());
            #pragma warning restore CS0618
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.FilterStringTypeColumnOnCallTable, global::Vapi.FilterStringArrayTypeColumnOnCallTable, global::Vapi.FilterNumberTypeColumnOnCallTable, global::Vapi.FilterNumberArrayTypeColumnOnCallTable, global::Vapi.FilterDateTypeColumnOnCallTable, global::Vapi.FilterStructuredOutputColumnOnCallTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.FilterStringTypeColumnOnCallTable, global::Vapi.FilterStringArrayTypeColumnOnCallTable, global::Vapi.FilterNumberTypeColumnOnCallTable, global::Vapi.FilterNumberArrayTypeColumnOnCallTable, global::Vapi.FilterDateTypeColumnOnCallTable, global::Vapi.FilterStructuredOutputColumnOnCallTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.FilterStringTypeColumnOnCallTable, global::Vapi.FilterStringArrayTypeColumnOnCallTable, global::Vapi.FilterNumberTypeColumnOnCallTable, global::Vapi.FilterNumberArrayTypeColumnOnCallTable, global::Vapi.FilterDateTypeColumnOnCallTable, global::Vapi.FilterStructuredOutputColumnOnCallTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<global::Vapi.JSONQueryOnCallTableWithStringTypeColumn, global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn, global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn, global::Vapi.JSONQueryOnEventsTable>());
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, double?>());
            #pragma warning restore CS0618
            #pragma warning disable CS0618 // Converter references a deprecated API model.
            options.Converters.Add(new global::Vapi.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            #pragma warning restore CS0618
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
                    typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder)

                    || typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder?)

                    || typeToConvert == typeof(global::Vapi.InsightTimeRangeWithStepStep)

                    || typeToConvert == typeof(global::Vapi.InsightTimeRangeWithStepStep?)

                    || typeToConvert == typeof(global::Vapi.BarInsightType)

                    || typeToConvert == typeof(global::Vapi.BarInsightType?)

                    || typeToConvert == typeof(global::Vapi.BarInsightGroupBy)

                    || typeToConvert == typeof(global::Vapi.BarInsightGroupBy?)

                    || typeToConvert == typeof(global::Vapi.PieInsightType)

                    || typeToConvert == typeof(global::Vapi.PieInsightType?)

                    || typeToConvert == typeof(global::Vapi.PieInsightGroupBy)

                    || typeToConvert == typeof(global::Vapi.PieInsightGroupBy?)

                    || typeToConvert == typeof(global::Vapi.LineInsightType)

                    || typeToConvert == typeof(global::Vapi.LineInsightType?)

                    || typeToConvert == typeof(global::Vapi.LineInsightGroupBy)

                    || typeToConvert == typeof(global::Vapi.LineInsightGroupBy?)

                    || typeToConvert == typeof(global::Vapi.TextInsightType)

                    || typeToConvert == typeof(global::Vapi.TextInsightType?)

                    || typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOGroupBy)

                    || typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOGroupBy?)

                    || typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOGroupBy)

                    || typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOGroupBy?)

                    || typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOGroupBy)

                    || typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOGroupBy?)

                    || typeToConvert == typeof(global::Vapi.UpdateTextInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.UpdateTextInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOGroupBy)

                    || typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOGroupBy?)

                    || typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOGroupBy)

                    || typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOGroupBy?)

                    || typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOGroupBy)

                    || typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOGroupBy?)

                    || typeToConvert == typeof(global::Vapi.CreateTextInsightFromCallTableDTOType)

                    || typeToConvert == typeof(global::Vapi.CreateTextInsightFromCallTableDTOType?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnType)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnType?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnTable)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnTable?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnColumn)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnColumn?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnOperation)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnOperation?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnType)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnType?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnTable)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnTable?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnColumn)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnColumn?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnOperation)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnOperation?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnType)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnType?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnTable)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnTable?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnColumn)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnColumn?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnOperation)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnOperation?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableType)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableType?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableTable)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableTable?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOn)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOn?)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOperation)

                    || typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOperation?)

                    || typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableColumn)

                    || typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableColumn?)

                    || typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableOperator)

                    || typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableOperator?)

                    || typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableColumn)

                    || typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableColumn?)

                    || typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableOperator)

                    || typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableOperator?)

                    || typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableColumn)

                    || typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableColumn?)

                    || typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableOperator)

                    || typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableOperator?)

                    || typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableColumn)

                    || typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableColumn?)

                    || typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableOperator)

                    || typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableOperator?)

                    || typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableColumn)

                    || typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableColumn?)

                    || typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableOperator)

                    || typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableOperator?)

                    || typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableColumn)

                    || typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableColumn?)

                    || typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableOperator)

                    || typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableOperator?)

                    || typeToConvert == typeof(global::Vapi.EventsTableStringConditionOperator)

                    || typeToConvert == typeof(global::Vapi.EventsTableStringConditionOperator?)

                    || typeToConvert == typeof(global::Vapi.EventsTableNumberConditionOperator)

                    || typeToConvert == typeof(global::Vapi.EventsTableNumberConditionOperator?)

                    || typeToConvert == typeof(global::Vapi.EventsTableBooleanConditionOperator)

                    || typeToConvert == typeof(global::Vapi.EventsTableBooleanConditionOperator?)

                    || typeToConvert == typeof(global::Vapi.InsightRunFormatPlanFormat)

                    || typeToConvert == typeof(global::Vapi.InsightRunFormatPlanFormat?)

                    || typeToConvert == typeof(global::Vapi.InsightType)

                    || typeToConvert == typeof(global::Vapi.InsightType?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerCreateRequestDiscriminatorType)

                    || typeToConvert == typeof(global::Vapi.InsightControllerCreateRequestDiscriminatorType?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerUpdateRequestDiscriminatorType)

                    || typeToConvert == typeof(global::Vapi.InsightControllerUpdateRequestDiscriminatorType?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerPreviewRequestDiscriminatorType)

                    || typeToConvert == typeof(global::Vapi.InsightControllerPreviewRequestDiscriminatorType?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortOrder)

                    || typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortOrder?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortBy)

                    || typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortBy?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerCreateResponseDiscriminatorType)

                    || typeToConvert == typeof(global::Vapi.InsightControllerCreateResponseDiscriminatorType?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerUpdateResponseDiscriminatorType)

                    || typeToConvert == typeof(global::Vapi.InsightControllerUpdateResponseDiscriminatorType?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerFindOneResponseDiscriminatorType)

                    || typeToConvert == typeof(global::Vapi.InsightControllerFindOneResponseDiscriminatorType?)

                    || typeToConvert == typeof(global::Vapi.InsightControllerRemoveResponseDiscriminatorType)

                    || typeToConvert == typeof(global::Vapi.InsightControllerRemoveResponseDiscriminatorType?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder))
                {
                    return new global::Vapi.JsonConverters.PaginationMetaSortOrderJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.PaginationMetaSortOrder?))
                {
                    return new global::Vapi.JsonConverters.PaginationMetaSortOrderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightTimeRangeWithStepStep))
                {
                    return new global::Vapi.JsonConverters.InsightTimeRangeWithStepStepJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightTimeRangeWithStepStep?))
                {
                    return new global::Vapi.JsonConverters.InsightTimeRangeWithStepStepNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.BarInsightType))
                {
                    return new global::Vapi.JsonConverters.BarInsightTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.BarInsightType?))
                {
                    return new global::Vapi.JsonConverters.BarInsightTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.BarInsightGroupBy))
                {
                    return new global::Vapi.JsonConverters.BarInsightGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.BarInsightGroupBy?))
                {
                    return new global::Vapi.JsonConverters.BarInsightGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.PieInsightType))
                {
                    return new global::Vapi.JsonConverters.PieInsightTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.PieInsightType?))
                {
                    return new global::Vapi.JsonConverters.PieInsightTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.PieInsightGroupBy))
                {
                    return new global::Vapi.JsonConverters.PieInsightGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.PieInsightGroupBy?))
                {
                    return new global::Vapi.JsonConverters.PieInsightGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LineInsightType))
                {
                    return new global::Vapi.JsonConverters.LineInsightTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LineInsightType?))
                {
                    return new global::Vapi.JsonConverters.LineInsightTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LineInsightGroupBy))
                {
                    return new global::Vapi.JsonConverters.LineInsightGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.LineInsightGroupBy?))
                {
                    return new global::Vapi.JsonConverters.LineInsightGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TextInsightType))
                {
                    return new global::Vapi.JsonConverters.TextInsightTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.TextInsightType?))
                {
                    return new global::Vapi.JsonConverters.TextInsightTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.UpdateBarInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.UpdateBarInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOGroupBy))
                {
                    return new global::Vapi.JsonConverters.UpdateBarInsightFromCallTableDTOGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateBarInsightFromCallTableDTOGroupBy?))
                {
                    return new global::Vapi.JsonConverters.UpdateBarInsightFromCallTableDTOGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.UpdatePieInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.UpdatePieInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOGroupBy))
                {
                    return new global::Vapi.JsonConverters.UpdatePieInsightFromCallTableDTOGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdatePieInsightFromCallTableDTOGroupBy?))
                {
                    return new global::Vapi.JsonConverters.UpdatePieInsightFromCallTableDTOGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.UpdateLineInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.UpdateLineInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOGroupBy))
                {
                    return new global::Vapi.JsonConverters.UpdateLineInsightFromCallTableDTOGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateLineInsightFromCallTableDTOGroupBy?))
                {
                    return new global::Vapi.JsonConverters.UpdateLineInsightFromCallTableDTOGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateTextInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.UpdateTextInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.UpdateTextInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.UpdateTextInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.CreateBarInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.CreateBarInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOGroupBy))
                {
                    return new global::Vapi.JsonConverters.CreateBarInsightFromCallTableDTOGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateBarInsightFromCallTableDTOGroupBy?))
                {
                    return new global::Vapi.JsonConverters.CreateBarInsightFromCallTableDTOGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.CreatePieInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.CreatePieInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOGroupBy))
                {
                    return new global::Vapi.JsonConverters.CreatePieInsightFromCallTableDTOGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreatePieInsightFromCallTableDTOGroupBy?))
                {
                    return new global::Vapi.JsonConverters.CreatePieInsightFromCallTableDTOGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.CreateLineInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.CreateLineInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOGroupBy))
                {
                    return new global::Vapi.JsonConverters.CreateLineInsightFromCallTableDTOGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateLineInsightFromCallTableDTOGroupBy?))
                {
                    return new global::Vapi.JsonConverters.CreateLineInsightFromCallTableDTOGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateTextInsightFromCallTableDTOType))
                {
                    return new global::Vapi.JsonConverters.CreateTextInsightFromCallTableDTOTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.CreateTextInsightFromCallTableDTOType?))
                {
                    return new global::Vapi.JsonConverters.CreateTextInsightFromCallTableDTOTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnType))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnType?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnTable))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnTableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnTable?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnTableNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnColumn))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnColumn?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnOperation))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnOperationJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStringTypeColumnOperation?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStringTypeColumnOperationNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnType))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnType?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnTable))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnTableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnTable?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnTableNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnColumn))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnColumn?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnOperation))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnOperationJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnOperation?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithNumberTypeColumnOperationNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnType))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnType?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnTable))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnTableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnTable?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnTableNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnColumn))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnColumn?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnOperation))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnOperationJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnOperation?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnCallTableWithStructuredOutputColumnOperationNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableType))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableType?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableTable))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableTableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableTable?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableTableNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOn))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableOnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOn?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOperation))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableOperationJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.JSONQueryOnEventsTableOperation?))
                {
                    return new global::Vapi.JsonConverters.JSONQueryOnEventsTableOperationNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableColumn))
                {
                    return new global::Vapi.JsonConverters.FilterStringTypeColumnOnCallTableColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableColumn?))
                {
                    return new global::Vapi.JsonConverters.FilterStringTypeColumnOnCallTableColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableOperator))
                {
                    return new global::Vapi.JsonConverters.FilterStringTypeColumnOnCallTableOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringTypeColumnOnCallTableOperator?))
                {
                    return new global::Vapi.JsonConverters.FilterStringTypeColumnOnCallTableOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableColumn))
                {
                    return new global::Vapi.JsonConverters.FilterNumberTypeColumnOnCallTableColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableColumn?))
                {
                    return new global::Vapi.JsonConverters.FilterNumberTypeColumnOnCallTableColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableOperator))
                {
                    return new global::Vapi.JsonConverters.FilterNumberTypeColumnOnCallTableOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberTypeColumnOnCallTableOperator?))
                {
                    return new global::Vapi.JsonConverters.FilterNumberTypeColumnOnCallTableOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableColumn))
                {
                    return new global::Vapi.JsonConverters.FilterDateTypeColumnOnCallTableColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableColumn?))
                {
                    return new global::Vapi.JsonConverters.FilterDateTypeColumnOnCallTableColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableOperator))
                {
                    return new global::Vapi.JsonConverters.FilterDateTypeColumnOnCallTableOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterDateTypeColumnOnCallTableOperator?))
                {
                    return new global::Vapi.JsonConverters.FilterDateTypeColumnOnCallTableOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableColumn))
                {
                    return new global::Vapi.JsonConverters.FilterStructuredOutputColumnOnCallTableColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableColumn?))
                {
                    return new global::Vapi.JsonConverters.FilterStructuredOutputColumnOnCallTableColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableOperator))
                {
                    return new global::Vapi.JsonConverters.FilterStructuredOutputColumnOnCallTableOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStructuredOutputColumnOnCallTableOperator?))
                {
                    return new global::Vapi.JsonConverters.FilterStructuredOutputColumnOnCallTableOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableColumn))
                {
                    return new global::Vapi.JsonConverters.FilterStringArrayTypeColumnOnCallTableColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableColumn?))
                {
                    return new global::Vapi.JsonConverters.FilterStringArrayTypeColumnOnCallTableColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableOperator))
                {
                    return new global::Vapi.JsonConverters.FilterStringArrayTypeColumnOnCallTableOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterStringArrayTypeColumnOnCallTableOperator?))
                {
                    return new global::Vapi.JsonConverters.FilterStringArrayTypeColumnOnCallTableOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableColumn))
                {
                    return new global::Vapi.JsonConverters.FilterNumberArrayTypeColumnOnCallTableColumnJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableColumn?))
                {
                    return new global::Vapi.JsonConverters.FilterNumberArrayTypeColumnOnCallTableColumnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableOperator))
                {
                    return new global::Vapi.JsonConverters.FilterNumberArrayTypeColumnOnCallTableOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.FilterNumberArrayTypeColumnOnCallTableOperator?))
                {
                    return new global::Vapi.JsonConverters.FilterNumberArrayTypeColumnOnCallTableOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.EventsTableStringConditionOperator))
                {
                    return new global::Vapi.JsonConverters.EventsTableStringConditionOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.EventsTableStringConditionOperator?))
                {
                    return new global::Vapi.JsonConverters.EventsTableStringConditionOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.EventsTableNumberConditionOperator))
                {
                    return new global::Vapi.JsonConverters.EventsTableNumberConditionOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.EventsTableNumberConditionOperator?))
                {
                    return new global::Vapi.JsonConverters.EventsTableNumberConditionOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.EventsTableBooleanConditionOperator))
                {
                    return new global::Vapi.JsonConverters.EventsTableBooleanConditionOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.EventsTableBooleanConditionOperator?))
                {
                    return new global::Vapi.JsonConverters.EventsTableBooleanConditionOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightRunFormatPlanFormat))
                {
                    return new global::Vapi.JsonConverters.InsightRunFormatPlanFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightRunFormatPlanFormat?))
                {
                    return new global::Vapi.JsonConverters.InsightRunFormatPlanFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightType))
                {
                    return new global::Vapi.JsonConverters.InsightTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightType?))
                {
                    return new global::Vapi.JsonConverters.InsightTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerCreateRequestDiscriminatorType))
                {
                    return new global::Vapi.JsonConverters.InsightControllerCreateRequestDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerCreateRequestDiscriminatorType?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerCreateRequestDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerUpdateRequestDiscriminatorType))
                {
                    return new global::Vapi.JsonConverters.InsightControllerUpdateRequestDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerUpdateRequestDiscriminatorType?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerUpdateRequestDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerPreviewRequestDiscriminatorType))
                {
                    return new global::Vapi.JsonConverters.InsightControllerPreviewRequestDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerPreviewRequestDiscriminatorType?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerPreviewRequestDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortOrder))
                {
                    return new global::Vapi.JsonConverters.InsightControllerFindAllSortOrderJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortOrder?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerFindAllSortOrderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortBy))
                {
                    return new global::Vapi.JsonConverters.InsightControllerFindAllSortByJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerFindAllSortBy?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerFindAllSortByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerCreateResponseDiscriminatorType))
                {
                    return new global::Vapi.JsonConverters.InsightControllerCreateResponseDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerCreateResponseDiscriminatorType?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerCreateResponseDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerUpdateResponseDiscriminatorType))
                {
                    return new global::Vapi.JsonConverters.InsightControllerUpdateResponseDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerUpdateResponseDiscriminatorType?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerUpdateResponseDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerFindOneResponseDiscriminatorType))
                {
                    return new global::Vapi.JsonConverters.InsightControllerFindOneResponseDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerFindOneResponseDiscriminatorType?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerFindOneResponseDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerRemoveResponseDiscriminatorType))
                {
                    return new global::Vapi.JsonConverters.InsightControllerRemoveResponseDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Vapi.InsightControllerRemoveResponseDiscriminatorType?))
                {
                    return new global::Vapi.JsonConverters.InsightControllerRemoveResponseDiscriminatorTypeNullableJsonConverter();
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
                    0 => new InsightSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}