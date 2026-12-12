
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Vapi
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VersionPinReference? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VersionPinReferenceSourceType? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VersionPinConflictResponseDTO? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VersionPinConflictResponseDTOError? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.VersionPinReference>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationVersionConflictResponseDTO? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationVersionConflictResponseDTOError? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantPinnedConflictResponseDTO? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantPinnedConflictResponseDTOError? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantManagedVapiAgentsDTO? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantManagedConflictResponseDTO? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantManagedConflictResponseDTOError? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackTranscriberPlan? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAITranscriber? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAzureSpeechTranscriber? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCustomTranscriber? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramTranscriber? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsTranscriber? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGladiaTranscriber? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGoogleTranscriber? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackTalkscriberTranscriber? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSpeechmaticsTranscriber? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAITranscriber? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaTranscriber? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSonioxTranscriber? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiTranscriber? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackReson8Transcriber? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAITranscriber? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAITranscriberProvider? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAITranscriberLanguage? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAITranscriberMode? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssemblyAITranscriberLanguageCode>? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAITranscriberLanguageCode? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAITranscriberSpeechModel? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureSpeechTranscriber? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureSpeechTranscriberProvider? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureSpeechTranscriberLanguage? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureSpeechTranscriberSegmentationStrategy? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaTranscriber? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaTranscriberProvider? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaTranscriberModel? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaTranscriberLanguage? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BackoffPlan? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Server? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomTranscriber? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomTranscriberProvider? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramTranscriber? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramTranscriberProvider? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.DeepgramTranscriberModel?, string>? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramTranscriberModel? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramTranscriberLanguage? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.DeepgramTranscriberRedactionItem>? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramTranscriberRedactionItem? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsTranscriber? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsTranscriberProvider? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsTranscriberModel? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsTranscriberCommitStrategy? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsTranscriberLanguage? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ElevenLabsTranscriberLanguage2>? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsTranscriberLanguage2? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaCustomVocabularyConfigDTO? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<string, global::Vapi.GladiaVocabularyItemDTO>>? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, global::Vapi.GladiaVocabularyItemDTO>? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaVocabularyItemDTO? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaTranscriber? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaTranscriberProvider? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaTranscriberModel? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaTranscriberLanguageBehaviour? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaTranscriberLanguage? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GladiaTranscriberLanguage>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaTranscriberRegion? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SonioxContextGeneralItem? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SonioxTranscriber? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SonioxTranscriberProvider? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SonioxTranscriberModel? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SonioxTranscriberLanguage? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SonioxTranscriberLanguage>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SonioxContextGeneralItem>? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsCustomVocabularyItem? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsTranscriber? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsTranscriberProvider? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsTranscriberModel? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsTranscriberLanguage? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsTranscriberOperatingPoint? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsTranscriberRegion? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SpeechmaticsCustomVocabularyItem>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsTranscriberNumeralStyle? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TalkscriberTranscriber? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TalkscriberTranscriberProvider? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TalkscriberTranscriberModel? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TalkscriberTranscriberLanguage? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleTranscriber? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleTranscriberProvider? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleTranscriberModel? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleTranscriberLanguage? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAITranscriber? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAITranscriberProvider? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAITranscriberModel? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAITranscriberLanguage? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiTranscriber? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiTranscriberProvider? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiTranscriberModel? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiTranscriberLanguage? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Reson8Transcriber? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Reson8TranscriberProvider? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Reson8TranscriberModel? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Reson8TranscriberFillerMode? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiTranscriber? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiTranscriberProvider? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiTranscriberVersion? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiTranscriberLanguage? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.VapiTranscriberLanguage>? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiTranscriberTurnTaking? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAITranscriberProvider? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAITranscriberLanguage? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAITranscriberMode? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.FallbackAssemblyAITranscriberLanguageCode>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAITranscriberLanguageCode? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAITranscriberSpeechModel? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAzureSpeechTranscriberProvider? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAzureSpeechTranscriberLanguage? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAzureSpeechTranscriberSegmentationStrategy? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaTranscriberProvider? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaTranscriberModel? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaTranscriberLanguage? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCustomTranscriberProvider? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramTranscriberProvider? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackDeepgramTranscriberModel?, string>? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramTranscriberModel? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramTranscriberLanguage? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.FallbackDeepgramTranscriberRedactionItem>? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramTranscriberRedactionItem? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsTranscriberProvider? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsTranscriberModel? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsTranscriberCommitStrategy? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsTranscriberLanguage? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.FallbackElevenLabsTranscriberLanguage2>? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsTranscriberLanguage2? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGladiaTranscriberProvider? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGladiaTranscriberModel? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGladiaTranscriberLanguageBehaviour? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGladiaTranscriberLanguage? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.FallbackGladiaTranscriberLanguage>? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGladiaTranscriberRegion? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSonioxTranscriberProvider? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSonioxTranscriberModel? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSonioxTranscriberLanguage? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.FallbackSonioxTranscriberLanguage>? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSpeechmaticsTranscriberProvider? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSpeechmaticsTranscriberModel? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSpeechmaticsTranscriberLanguage? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSpeechmaticsTranscriberOperatingPoint? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSpeechmaticsTranscriberRegion? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSpeechmaticsTranscriberNumeralStyle? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackTalkscriberTranscriberProvider? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackTalkscriberTranscriberModel? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackTalkscriberTranscriberLanguage? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGoogleTranscriberProvider? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGoogleTranscriberModel? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackGoogleTranscriberLanguage? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAITranscriberProvider? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAITranscriberModel? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAITranscriberLanguage? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiTranscriberProvider? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiTranscriberModel? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiTranscriberLanguage? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackReson8TranscriberProvider? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackReson8TranscriberModel? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackReson8TranscriberFillerMode? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LangfuseObservabilityPlan? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LangfuseObservabilityPlanProvider? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextContent? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextContentType? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextContentLanguage? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Condition? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ConditionOperator? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageStart? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TextContent>? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageStartType? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Condition>? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageComplete? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageCompleteType? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageCompleteRole? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageFailed? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageFailedType? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageFailedRole? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageDelayed? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageDelayedType? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MessageTarget? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MessageTargetRole? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexCondition? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexConditionType? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LiquidCondition? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LiquidConditionType? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroupCondition? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroupConditionType? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroupConditionOperator? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.RegexCondition, global::Vapi.LiquidCondition, global::Vapi.GroupCondition>>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.RegexCondition, global::Vapi.LiquidCondition, global::Vapi.GroupCondition>? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolRejectionPlan? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDtmfToolDTO? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.ToolMessageStart, global::Vapi.ToolMessageComplete, global::Vapi.ToolMessageFailed, global::Vapi.ToolMessageDelayed>>? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ToolMessageStart, global::Vapi.ToolMessageComplete, global::Vapi.ToolMessageFailed, global::Vapi.ToolMessageDelayed>? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDtmfToolDTOType? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEndCallToolDTO? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEndCallToolDTOType? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVoicemailToolDTO? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVoicemailToolDTOType? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JsonSchema? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JsonSchemaType? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Vapi.JsonSchema>? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JsonSchemaFormat? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VariableExtractionAlias? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VariableExtractionPlan? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.VariableExtractionAlias>? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolParameter? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, double?, bool?, object, byte[]>? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIFunctionParameters? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIFunctionParametersType? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIFunction? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateFunctionToolDTO? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateFunctionToolDTOType? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolParameter>? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GhlToolMetadata? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGhlToolDTO? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGhlToolDTOType? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeToolMetadata? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMakeToolDTO? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMakeToolDTOType? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomMessage? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomMessageType? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferDestinationAssistant? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, global::Vapi.CustomMessage>? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferDestinationAssistantType? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferDestinationAssistantTransferMode? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferFallbackPlan? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferAssistantModel? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferAssistantModelProvider? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexOption? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexOptionType? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantCustomEndpointingRule? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantCustomEndpointingRuleType? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.RegexOption>? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomerCustomEndpointingRule? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomerCustomEndpointingRuleType? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BothCustomEndpointingRule? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BothCustomEndpointingRuleType? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSmartEndpointingPlan? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSmartEndpointingPlanProvider? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LivekitSmartEndpointingPlan? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LivekitSmartEndpointingPlanProvider? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomEndpointingModelSmartEndpointingPlan? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomEndpointingModelSmartEndpointingPlanProvider? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptionEndpointingPlan? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StartSpeakingPlan? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<bool?, global::Vapi.StartSpeakingPlanSmartEndpointingEnabled?>? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StartSpeakingPlanSmartEndpointingEnabled? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.VapiSmartEndpointingPlan, global::Vapi.LivekitSmartEndpointingPlan, global::Vapi.CustomEndpointingModelSmartEndpointingPlan>? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.AssistantCustomEndpointingRule, global::Vapi.CustomerCustomEndpointingRule, global::Vapi.BothCustomEndpointingRule>>? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AssistantCustomEndpointingRule, global::Vapi.CustomerCustomEndpointingRule, global::Vapi.BothCustomEndpointingRule>? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmartDenoisingPlan? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FourierDenoisingPlan? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BackgroundSpeechDenoisingPlan? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferAssistant? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAIVoice? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureVoice? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaVoice? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomVoice? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramVoice? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsVoice? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HumeVoice? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LMNTVoice? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NeuphonicVoice? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIVoice? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTVoice? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WellSaidVoice? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIVoice? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmallestAIVoice? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoice? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SesameVoice? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InworldVoice? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxVoice? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiVoice? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MicrosoftVoice? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TransferAssistantBackgroundSound?, string>? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferAssistantBackgroundSound? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferAssistantFirstMessageMode? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookAssistantSpeechInterrupted? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookCustomerSpeechInterrupted? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookCustomerSpeechTimeout? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookModelResponseTimeout? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookTranscriberEndpointedSpeechLowConfidence? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferCancelToolUserEditable? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferCancelToolUserEditableType? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferSuccessfulToolUserEditable? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferSuccessfulToolUserEditableType? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SummaryPlan? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferPlan? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferPlanMode? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ContextEngineeringPlanLastNMessages, global::Vapi.ContextEngineeringPlanNone, global::Vapi.ContextEngineeringPlanAll>? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanLastNMessages? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanNone? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanAll? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferDestinationNumber? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferDestinationNumberType? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferDestinationSip? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferDestinationSipType? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTransferCallToolDTO? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTransferCallToolDTOType? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.TransferDestinationAssistant, global::Vapi.TransferDestinationNumber, global::Vapi.TransferDestinationSip>>? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TransferDestinationAssistant, global::Vapi.TransferDestinationNumber, global::Vapi.TransferDestinationSip>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanLastNMessagesType? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanNoneType? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanAllType? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanUserAndAssistantMessages? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanUserAndAssistantMessagesType? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanPreviousAssistantMessages? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ContextEngineeringPlanPreviousAssistantMessagesType? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentPlanStayOnLine? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentPlanStayOnLineFirstMessageMode? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentPlanStayOnLineType? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentPlanVerbal? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentPlanVerbalFirstMessageMode? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentPlanVerbalType? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SecurityFilterBase? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SecurityFilterPlan? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SecurityFilterBase>? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SecurityFilterPlanMode? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CompliancePlan? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentPlan? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CompliancePlanRecordingConsentPlanDiscriminator? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CompliancePlanRecordingConsentPlanDiscriminatorType? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredDataPlan? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredDataMultiPlan? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SuccessEvaluationPlan? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SuccessEvaluationPlanRubric? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalysisPlan? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.StructuredDataMultiPlan>? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptPlan? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinMessagesCondition? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinMessagesConditionType? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinCallDurationCondition? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinCallDurationConditionType? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EndedReasonCondition? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EndedReasonConditionType? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EndedReasonConditionOperator? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComplianceOverride? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateStructuredOutputDTO? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateStructuredOutputDTOType? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowOpenAIModel? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowAnthropicModel? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowAnthropicBedrockModel? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowGoogleModel? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowCustomModel? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.MinMessagesCondition, global::Vapi.MinCallDurationCondition, global::Vapi.EndedReasonCondition>>? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.MinMessagesCondition, global::Vapi.MinCallDurationCondition, global::Vapi.EndedReasonCondition>? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NumberComparatorScorecardMetricCondition? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NumberComparatorScorecardMetricConditionType? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NumberComparatorScorecardMetricConditionComparator? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BooleanComparatorScorecardMetricCondition? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BooleanComparatorScorecardMetricConditionType? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BooleanComparatorScorecardMetricConditionComparator? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScorecardMetric? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.NumberComparatorScorecardMetricCondition, global::Vapi.BooleanComparatorScorecardMetricCondition>>? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.NumberComparatorScorecardMetricCondition, global::Vapi.BooleanComparatorScorecardMetricCondition>? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateScorecardDTO? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ScorecardMetric>? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ArtifactPlan? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ArtifactPlanRecordingFormat? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ArtifactPlanVideoRecordingResolution? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateStructuredOutputDTO>? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateScorecardDTO>? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StopSpeakingPlan? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MonitorPlan? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KeypadInputPlan? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KeypadInputPlanDelimiters? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTO? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicModel? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockModel? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnyscaleModel? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CerebrasModel? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomLLMModel? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepInfraModel? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepSeekModel? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleModel? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroqModel? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InflectionAIModel? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxLLMModel? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModel? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenRouterModel? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PerplexityAIModel? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhonicModel? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIModel? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TogetherAIModel? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiModel? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiModel? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTOFirstMessageMode? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTOVoicemailDetection? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleVoicemailDetectionPlan? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIVoicemailDetectionPlan? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioVoicemailDetectionPlan? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoicemailDetectionPlan? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TransientAssistantDTOClientMessage>? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTOClientMessage? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TransientAssistantDTOServerMessage>? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTOServerMessage? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TransientAssistantDTOBackgroundSound?, string>? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTOBackgroundSound? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TransportConfigurationTwilio>? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransportConfigurationTwilio? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem10>? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem10? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAnthropicCredentialDTO? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAnthropicBedrockCredentialDTO? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAnyscaleCredentialDTO? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssemblyAICredentialDTO? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureCredentialDTO? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureOpenAICredentialDTO? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateByoSipTrunkCredentialDTO? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCartesiaCredentialDTO? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCerebrasCredentialDTO? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCloudflareCredentialDTO? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomLLMCredentialDTO? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDeepgramCredentialDTO? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDeepInfraCredentialDTO? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDeepSeekCredentialDTO? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateElevenLabsCredentialDTO? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGcpCredentialDTO? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGladiaCredentialDTO? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelCredentialDTO? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleVertexCredentialDTO? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCredentialDTO? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGroqCredentialDTO? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateHumeCredentialDTO? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateInflectionAICredentialDTO? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateLangfuseCredentialDTO? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateLmntCredentialDTO? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMakeCredentialDTO? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMistralCredentialDTO? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateNeuphonicCredentialDTO? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOpenAICredentialDTO? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOpenRouterCredentialDTO? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePerplexityAICredentialDTO? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePlayHTCredentialDTO? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateRimeAICredentialDTO? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateRunpodCredentialDTO? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateS3CredentialDTO? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateS3CompatibleCredentialDTO? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSmallestAICredentialDTO? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSpeechmaticsCredentialDTO? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSonioxCredentialDTO? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateReson8CredentialDTO? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSupabaseCredentialDTO? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTavusCredentialDTO? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTogetherAICredentialDTO? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTwilioCredentialDTO? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVonageCredentialDTO? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebhookCredentialDTO? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomCredentialDTO? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateXAiCredentialDTO? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMicrosoftCredentialDTO? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarOAuth2ClientCredentialDTO? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarOAuth2AuthorizationCredentialDTO? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleSheetsOAuth2AuthorizationCredentialDTO? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSlackOAuth2AuthorizationCredentialDTO? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelMCPCredentialDTO? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateInworldCredentialDTO? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMinimaxCredentialDTO? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWellSaidCredentialDTO? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEmailCredentialDTO? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSlackWebhookCredentialDTO? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTOCredentialDiscriminator? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientAssistantDTOCredentialDiscriminatorProvider? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookCallEnding? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionCreatedHook? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverrides? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverridesFirstMessageMode? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverridesVoicemailDetection? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantOverridesClientMessage>? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverridesClientMessage? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantOverridesServerMessage>? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverridesServerMessage? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AssistantOverridesBackgroundSound?, string>? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverridesBackgroundSound? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem5>? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem5? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverridesCredentialDiscriminator? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantOverridesCredentialDiscriminatorProvider? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateApiRequestToolDTO? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBashToolDTO? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCodeToolDTO? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateComputerToolDTO? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelCalendarAvailabilityToolDTO? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelCalendarEventCreateToolDTO? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelContactCreateToolDTO? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelContactGetToolDTO? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarCheckAvailabilityToolDTO? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarCreateEventToolDTO? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleSheetsRowAppendToolDTO? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateHandoffToolDTO? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMcpToolDTO? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateQueryToolDTO? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSlackSendMessageToolDTO? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSmsToolDTO? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTextEditorToolDTO? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSipRequestToolDTO? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffDestinationAssistant? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffDestinationAssistantType? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffDestinationDynamic? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffDestinationDynamicType? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SquadMemberDTO? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.TransferDestinationAssistant, global::Vapi.HandoffDestinationAssistant>>? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TransferDestinationAssistant, global::Vapi.HandoffDestinationAssistant>? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSquadDTO? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SquadMemberDTO>? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffDestinationSquad? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffDestinationSquadType? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateHandoffToolDTOType? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.HandoffDestinationAssistant, global::Vapi.HandoffDestinationDynamic, global::Vapi.HandoffDestinationSquad>>? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.HandoffDestinationAssistant, global::Vapi.HandoffDestinationDynamic, global::Vapi.HandoffDestinationSquad>? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomKnowledgeBaseDTO? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomKnowledgeBaseDTOProvider? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBase? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseProvider? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseModel? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateQueryToolDTOType? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.KnowledgeBase>? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarCreateEventToolDTOType? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleSheetsRowAppendToolDTOType? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarCheckAvailabilityToolDTOType? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSlackSendMessageToolDTOType? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.McpToolMessages? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.McpToolMetadata? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.McpToolMetadataProtocol? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMcpToolDTOType? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.McpToolMessages>? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelCalendarAvailabilityToolDTOType? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelCalendarEventCreateToolDTOType? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelContactCreateToolDTOType? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelContactGetToolDTOType? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIMessage? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIMessageRole? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolRef? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OpenAIMessage>? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolRef>? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnyscaleModelProvider? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicThinkingConfig? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicThinkingConfigType? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicModelModel? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicModelReasoningEffort? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicModelProvider? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockModelProvider? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockModelModel? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AnthropicBedrockModelFallbackModel>? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockModelFallbackModel? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockModelReasoningEffort? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CerebrasModelModel? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CerebrasModelProvider? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomLLMModelProvider? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomLLMModelMetadataSendMode? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepInfraModelProvider? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepSeekModelModel? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepSeekModelProvider? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GeminiMultimodalLivePrebuiltVoiceConfig? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GeminiMultimodalLivePrebuiltVoiceConfigVoiceName? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GeminiMultimodalLiveVoiceConfig? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GeminiMultimodalLiveSpeechConfig? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleRealtimeConfig? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleModelModel? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleModelProvider? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroqModelModel? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroqModelProvider? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InflectionAIModelModel? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InflectionAIModelProvider? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxLLMModelProvider? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxLLMModelModel? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAISpeaker? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OpenAISpeakerPersonalityPack>? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAISpeakerPersonalityPack? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIReasonerSkill? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Guid>? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIReasoner? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIReasonerProvider? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIReasonerModel? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIReasonerReasoningEffort? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OpenAIReasonerSkill>? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModelProvider? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModelModel? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OpenAIModelFallbackModel>? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModelFallbackModel? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModelToolStrictCompatibilityMode? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModelPromptCacheRetention? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModelServiceTier? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIModelReasoningEffort? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenRouterModelProvider? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PerplexityAIModelProvider? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhonicModelProvider? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhonicModelModel? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIModelModel? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIModelProvider? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TogetherAIModelProvider? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HangupNode? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HangupNodeType? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowOpenAIModelProvider? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowOpenAIModelModel? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowOpenAIModelReasoningEffort? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowAnthropicModelProvider? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowAnthropicModelModel? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowAnthropicBedrockModelProvider? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowAnthropicBedrockModelModel? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowGoogleModelProvider? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowGoogleModelModel? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowCustomModelProvider? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowCustomModelMetadataSendMode? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GlobalNodePlan? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ConversationNode? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ConversationNodeType? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolNode? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolNodeType? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoicemailDetectionBackoffPlan? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleVoicemailDetectionPlanProvider? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleVoicemailDetectionPlanType? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIVoicemailDetectionPlanProvider? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIVoicemailDetectionPlanType? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioVoicemailDetectionPlanProvider? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TwilioVoicemailDetectionPlanVoicemailDetectionType>? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioVoicemailDetectionPlanVoicemailDetectionType? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoicemailDetectionPlanProvider? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoicemailDetectionPlanType? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferHookAction? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferHookActionType? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TransferDestinationNumber, global::Vapi.TransferDestinationSip>? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionCallHookAction? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionCallHookActionType? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SayHookAction? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SayHookActionType? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, global::System.Collections.Generic.IList<string>>? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.SystemMessage, global::Vapi.UserMessage, global::Vapi.AssistantMessage, global::Vapi.ToolMessage, global::Vapi.DeveloperMessage>>>? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.SystemMessage, global::Vapi.UserMessage, global::Vapi.AssistantMessage, global::Vapi.ToolMessage, global::Vapi.DeveloperMessage>>? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SystemMessage, global::Vapi.UserMessage, global::Vapi.AssistantMessage, global::Vapi.ToolMessage, global::Vapi.DeveloperMessage>? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SystemMessage? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UserMessage? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessage? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessage? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeveloperMessage? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MessageAddHookAction? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MessageAddHookActionType? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookFilter? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookFilterType? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookCallEndingOn? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.ToolCallHookAction, global::Vapi.MessageAddHookAction>>? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ToolCallHookAction, global::Vapi.MessageAddHookAction>? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallHookAction? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHookFilter>? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookAssistantSpeechInterruptedOn? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.SayHookAction, global::Vapi.ToolCallHookAction, global::Vapi.MessageAddHookAction>>? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SayHookAction, global::Vapi.ToolCallHookAction, global::Vapi.MessageAddHookAction>? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookCustomerSpeechInterruptedOn? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallHookActionType? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomerSpeechTimeoutOptions? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomerSpeechTimeoutOptionsTriggerResetMode? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHookModelResponseTimeoutOn? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AIEdgeCondition? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AIEdgeConditionType? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Edge? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowUserEditable? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.ConversationNode, global::Vapi.ToolNode>>? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ConversationNode, global::Vapi.ToolNode>? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.WorkflowUserEditableBackgroundSound?, string>? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowUserEditableBackgroundSound? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem8>? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem8? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowUserEditableCredentialDiscriminator? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowUserEditableCredentialDiscriminatorProvider? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowUserEditableVoicemailDetection? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Edge>? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiModelProvider? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiModelModel? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiModelProvider? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExactReplacement? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExactReplacementType? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexReplacement? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexReplacementType? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FormatPlan? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.ExactReplacement, global::Vapi.RegexReplacement>>? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ExactReplacement, global::Vapi.RegexReplacement>? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.FormatPlanFormattersEnabledItem>? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FormatPlanFormattersEnabledItem? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChunkPlan? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ChunkPlanPunctuationBoundarie>? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChunkPlanPunctuationBoundarie? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackPlan? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAIVoice? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAzureVoice? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaVoice? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackHumeVoice? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCustomVoice? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramVoice? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsVoice? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackVapiVoice? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackLMNTVoice? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAIVoice? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackPlayHTVoice? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackWellSaidVoice? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackRimeAIVoice? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSmallestAIVoice? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackNeuphonicVoice? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSesameVoice? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackInworldVoice? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiVoice? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMicrosoftVoice? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureVoiceProvider? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AzureVoiceVoiceId?, string>? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureVoiceVoiceId? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAIVoiceProvider? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAIVoiceModel? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAIVoiceLanguage? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaExperimentalControls? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.CartesiaExperimentalControlsSpeed?, double?>? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaExperimentalControlsSpeed? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaExperimentalControlsEmotion? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaGenerationConfigExperimental? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaGenerationConfig? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaVoiceProvider? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaVoiceModel? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaVoiceLanguage? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomVoiceProvider? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramVoiceProvider? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramVoiceVoiceId? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramVoiceModel? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsPronunciationDictionaryLocator? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsVoiceProvider? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ElevenLabsVoiceVoiceId?, string>? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsVoiceVoiceId? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsVoiceModel? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ElevenLabsPronunciationDictionaryLocator>? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WellSaidVoiceProvider? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WellSaidVoiceModel? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HumeVoiceProvider? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HumeVoiceModel? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LMNTVoiceProvider? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.LMNTVoiceVoiceId?, string>? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LMNTVoiceVoiceId? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LMNTVoiceLanguage? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NeuphonicVoiceProvider? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NeuphonicVoiceModel? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIVoiceProvider? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnyOf<global::Vapi.OpenAIVoiceVoiceId?, string>? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIVoiceVoiceId? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIVoiceModel? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTVoiceProvider? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.PlayHTVoiceVoiceId?, string>? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTVoiceVoiceId? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTVoiceEmotion? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTVoiceModel? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTVoiceLanguage? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIVoiceProvider? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.RimeAIVoiceVoiceId?, string>? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIVoiceVoiceId? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIVoiceModel? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAIVoiceLanguage? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SesameVoiceProvider? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SesameVoiceModel? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmallestAIVoiceProvider? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SmallestAIVoiceVoiceId?, string>? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmallestAIVoiceVoiceId? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmallestAIVoiceModel? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiPronunciationDictionaryLocator? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiPronunciationDictionaryLocatorProvider? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoiceProvider? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.VapiVoiceVersion2?, double?>? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoiceVersion2? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoiceLanguage? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.VapiPronunciationDictionaryLocator>? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InworldVoiceProvider? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InworldVoiceVoiceId? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InworldVoiceModel? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InworldVoiceLanguageCode? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxVoiceProvider? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxVoiceModel? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxVoiceSubtitleType? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxVoiceRegion? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MinimaxVoiceLanguageBoost? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMinimaxVoice? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMinimaxVoiceProvider? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMinimaxVoiceModel? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMinimaxVoiceSubtitleType? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMinimaxVoiceRegion? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMinimaxVoiceLanguageBoost? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackWellSaidVoiceProvider? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackWellSaidVoiceModel? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiVoiceProvider? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiVoiceVoiceId? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XaiVoiceLanguage? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MicrosoftVoiceProvider? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MicrosoftVoiceVoiceId? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MicrosoftVoiceStyle? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MicrosoftVoiceRole? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAzureVoiceProvider? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackAzureVoiceVoiceId?, string>? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAzureVoiceVoiceId? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAIVoiceProvider? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAIVoiceModel? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackAssemblyAIVoiceLanguage? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaVoiceProvider? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaVoiceModel? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCartesiaVoiceLanguage? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackCustomVoiceProvider? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramVoiceProvider? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramVoiceVoiceId? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackDeepgramVoiceModel? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsVoiceProvider? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackElevenLabsVoiceVoiceId?, string>? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsVoiceVoiceId? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackElevenLabsVoiceModel? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackHumeVoiceProvider? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackHumeVoiceModel? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackLMNTVoiceProvider? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackLMNTVoiceVoiceId?, string>? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackLMNTVoiceVoiceId? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackLMNTVoiceLanguage? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackNeuphonicVoiceProvider? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackNeuphonicVoiceModel? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAIVoiceProvider? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnyOf<global::Vapi.FallbackOpenAIVoiceVoiceId?, string>? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAIVoiceVoiceId? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackOpenAIVoiceModel? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackPlayHTVoiceProvider? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackPlayHTVoiceVoiceId?, string>? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackPlayHTVoiceVoiceId? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackPlayHTVoiceEmotion? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackPlayHTVoiceModel? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackPlayHTVoiceLanguage? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackRimeAIVoiceProvider? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackRimeAIVoiceVoiceId?, string>? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackRimeAIVoiceVoiceId? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackRimeAIVoiceModel? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackRimeAIVoiceLanguage? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSesameVoiceProvider? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSesameVoiceModel? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSmallestAIVoiceProvider? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackSmallestAIVoiceVoiceId?, string>? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSmallestAIVoiceVoiceId? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackSmallestAIVoiceModel? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackVapiVoiceProvider? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.FallbackVapiVoiceVersion2?, double?>? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackVapiVoiceVersion2? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackVapiVoiceLanguage? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackInworldVoiceProvider? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackInworldVoiceVoiceId? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackInworldVoiceModel? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackInworldVoiceLanguageCode? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiVoiceProvider? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiVoiceVoiceId? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackXaiVoiceLanguage? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMicrosoftVoiceProvider? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMicrosoftVoiceVoiceId? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMicrosoftVoiceStyle? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FallbackMicrosoftVoiceRole? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransportConfigurationTwilioProvider? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransportConfigurationTwilioRecordingChannels? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAnthropicCredentialDTOProvider? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAnthropicBedrockCredentialDTOProvider? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAnthropicBedrockCredentialDTORegion? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AWSIAMCredentialsAuthenticationPlan, global::Vapi.AWSStsAuthenticationPlan>? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSIAMCredentialsAuthenticationPlan? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSStsAuthenticationPlan? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAnyscaleCredentialDTOProvider? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssemblyAICredentialDTOProvider? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureBlobStorageBucketPlan? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureCredentialDTOProvider? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureCredentialDTOService? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureCredentialDTORegion? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureOpenAIDeployment? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureOpenAIDeploymentModel? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureOpenAICredentialDTOProvider? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureOpenAICredentialDTORegion? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateAzureOpenAICredentialDTOModel>? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAzureOpenAICredentialDTOModel? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AzureOpenAIDeployment>? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipTrunkGateway? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipTrunkGatewayOutboundProtocol? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipTrunkOutboundSipRegisterPlan? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipTrunkOutboundAuthenticationPlan? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateByoSipTrunkCredentialDTOProvider? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SipTrunkGateway>? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCartesiaCredentialDTOProvider? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CloudflareR2BucketPlan? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCloudflareCredentialDTOProvider? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OAuth2AuthenticationPlan? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OAuth2AuthenticationPlanType? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomLLMCredentialDTOProvider? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDeepgramCredentialDTOProvider? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDeepInfraCredentialDTOProvider? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateDeepSeekCredentialDTOProvider? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateElevenLabsCredentialDTOProvider? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateElevenLabsCredentialDTOApiUrl? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GcpKey? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BucketPlan? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGcpCredentialDTOProvider? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGladiaCredentialDTOProvider? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelCredentialDTOProvider? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGroqCredentialDTOProvider? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateLangfuseCredentialDTOProvider? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateLmntCredentialDTOProvider? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMakeCredentialDTOProvider? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOpenAICredentialDTOProvider? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOpenRouterCredentialDTOProvider? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePerplexityAICredentialDTOProvider? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePlayHTCredentialDTOProvider? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateRimeAICredentialDTOProvider? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateRunpodCredentialDTOProvider? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateS3CredentialDTOProvider? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SupabaseBucketPlan? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SupabaseBucketPlanRegion? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSupabaseCredentialDTOProvider? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSmallestAICredentialDTOProvider? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTavusCredentialDTOProvider? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTogetherAICredentialDTOProvider? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTwilioCredentialDTOProvider? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVonageCredentialDTOProvider? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebhookCredentialDTOProvider? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AuthenticationPlan6? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HMACAuthenticationPlan? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BearerAuthenticationPlan? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebhookCredentialDTOAuthenticationPlanDiscriminator? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebhookCredentialDTOAuthenticationPlanDiscriminatorType? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateXAiCredentialDTOProvider? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarOAuth2ClientCredentialDTOProvider? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCalendarOAuth2AuthorizationCredentialDTOProvider? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleSheetsOAuth2AuthorizationCredentialDTOProvider? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSlackOAuth2AuthorizationCredentialDTOProvider? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMinimaxCredentialDTOProvider? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EndpointedSpeechLowConfidenceOptions? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionCreatedHookOn? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolCallHookAction>? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SQLInjectionSecurityFilter? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SQLInjectionSecurityFilterType? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XSSSecurityFilter? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XSSSecurityFilterType? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SSRFSecurityFilter? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SSRFSecurityFilterType? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RCESecurityFilter? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RCESecurityFilterType? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PromptInjectionSecurityFilter? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PromptInjectionSecurityFilterType? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexSecurityFilter? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RegexSecurityFilterType? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTO? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTOFirstMessageMode? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTOVoicemailDetection? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateAssistantDTOClientMessage>? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTOClientMessage? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateAssistantDTOServerMessage>? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTOServerMessage? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.CreateAssistantDTOBackgroundSound?, string>? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTOBackgroundSound? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem6>? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem6? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTOCredentialDiscriminator? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDTOCredentialDiscriminatorProvider? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ModelDeprecationNotice? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ModelDeprecationNoticeReplacementStatus? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantFallbackWarning? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantFallbackWarningCode? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponse? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponseFirstMessageMode? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponseVoicemailDetection? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantSaveResponseClientMessage>? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponseClientMessage? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantSaveResponseServerMessage>? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponseServerMessage? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AssistantSaveResponseBackgroundSound?, string>? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponseBackgroundSound? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem9>? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem9? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponseCredentialDiscriminator? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSaveResponseCredentialDiscriminatorProvider? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ModelDeprecationNotice>? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantFallbackWarning>? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Assistant? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantFirstMessageMode? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVoicemailDetection? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantClientMessage>? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantClientMessage? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantServerMessage>? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantServerMessage? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AssistantBackgroundSound?, string>? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantBackgroundSound? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem14>? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem14? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantCredentialDiscriminator? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantCredentialDiscriminatorProvider? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ValidateBackgroundSoundUrlDTO? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BackgroundSoundUrlValidationResult? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BackgroundSoundUrlValidationResultReason? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PaginationMeta? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PaginationMetaSortOrder? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantPaginatedResponse? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Assistant>? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraft? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftFirstMessageMode? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftVoicemailDetection? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantDraftClientMessage>? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftClientMessage? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantDraftServerMessage>? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftServerMessage? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AssistantDraftBackgroundSound?, string>? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftBackgroundSound? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem>? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftCredentialDiscriminator? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftCredentialDiscriminatorProvider? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftPaginatedMetadata? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftPaginatedResponse? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantDraft>? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LegacyAssistantVersion? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LegacyAssistantVersionPaginatedResponse? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.LegacyAssistantVersion>? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersion? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionFirstMessageMode? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionVoicemailDetection? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantVersionClientMessage>? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionClientMessage? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantVersionServerMessage>? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionServerMessage? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AssistantVersionBackgroundSound?, string>? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionBackgroundSound? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem2>? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem2? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionCredentialDiscriminator? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionCredentialDiscriminatorProvider? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionPaginatedMetadata? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantVersionPaginatedResponse? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantVersion>? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantVersionMetadataDTO? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTO? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTOFirstMessageMode? Type1048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTOVoicemailDetection? Type1049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateAssistantDraftDTOClientMessage>? Type1050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTOClientMessage? Type1051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateAssistantDraftDTOServerMessage>? Type1052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTOServerMessage? Type1053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.CreateAssistantDraftDTOBackgroundSound?, string>? Type1054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTOBackgroundSound? Type1055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem11>? Type1056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem11? Type1057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTOCredentialDiscriminator? Type1058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateAssistantDraftDTOCredentialDiscriminatorProvider? Type1059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantDraftConflictResponseDTO? Type1060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTO? Type1061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTOFirstMessageMode? Type1062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTOVoicemailDetection? Type1063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.UpdateAssistantDraftDTOClientMessage>? Type1064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTOClientMessage? Type1065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.UpdateAssistantDraftDTOServerMessage>? Type1066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTOServerMessage? Type1067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.UpdateAssistantDraftDTOBackgroundSound?, string>? Type1068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTOBackgroundSound? Type1069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem12>? Type1070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem12? Type1071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTOCredentialDiscriminator? Type1072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDraftDTOCredentialDiscriminatorProvider? Type1073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTO? Type1074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTOFirstMessageMode? Type1075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTOVoicemailDetection? Type1076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.UpdateAssistantDTOClientMessage>? Type1077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTOClientMessage? Type1078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.UpdateAssistantDTOServerMessage>? Type1079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTOServerMessage? Type1080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.UpdateAssistantDTOBackgroundSound?, string>? Type1081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTOBackgroundSound? Type1082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem7>? Type1083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem7? Type1084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTOCredentialDiscriminator? Type1085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssistantDTOCredentialDiscriminatorProvider? Type1086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantGoalErrorDTO? Type1087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantGoalCreateDTO? Type1088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantGoalDTO? Type1089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantGoalSetDTO? Type1090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Squad? Type1091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SquadVersion? Type1092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SquadVersionPaginatedMetadata? Type1093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SquadVersionPaginatedResponse? Type1094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SquadVersion>? Type1095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSquadDTO? Type1096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Workflow? Type1097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.WorkflowBackgroundSound?, string>? Type1098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowBackgroundSound? Type1099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem13>? Type1100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem13? Type1101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowCredentialDiscriminator? Type1102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowCredentialDiscriminatorProvider? Type1103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowVoicemailDetection? Type1104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWorkflowDTO? Type1105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.CreateWorkflowDTOBackgroundSound?, string>? Type1106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWorkflowDTOBackgroundSound? Type1107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem3>? Type1108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem3? Type1109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWorkflowDTOCredentialDiscriminator? Type1110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWorkflowDTOCredentialDiscriminatorProvider? Type1111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWorkflowDTOVoicemailDetection? Type1112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWorkflowDTO? Type1113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.UpdateWorkflowDTOBackgroundSound?, string>? Type1114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWorkflowDTOBackgroundSound? Type1115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CredentialsItem4>? Type1116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialsItem4? Type1117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWorkflowDTOCredentialDiscriminator? Type1118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWorkflowDTOCredentialDiscriminatorProvider? Type1119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWorkflowDTOVoicemailDetection? Type1120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SubscriptionLimits? Type1121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptWordConfidence? Type1122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UserMessageMetadata? Type1123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TranscriptWordConfidence>? Type1124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UserMessageConfidenceSource? Type1125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BotMessage? Type1126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallMessage? Type1127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallResultMessageWarning? Type1128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallResultMessageWarningType? Type1129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallResultMessage? Type1130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolCallResultMessageWarning>? Type1131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransportCost? Type1132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransportCostType? Type1133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransportCostProvider? Type1134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriberCost? Type1135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriberCostType? Type1136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ModelCostServiceTierBreakdown? Type1137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ModelCost? Type1138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ModelCostType? Type1139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ModelCostServiceTierBreakdown>? Type1140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoiceCost? Type1141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoiceCostType? Type1142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatCost? Type1143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatCostType? Type1144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiCost? Type1145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiCostType? Type1146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiCostSubType? Type1147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoicemailDetectionCost? Type1148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoicemailDetectionCostType? Type1149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoicemailDetectionCostProvider? Type1150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputCostBreakdown? Type1151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalysisCost? Type1152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalysisCostType? Type1153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalysisCostAnalysisType? Type1154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.StructuredOutputCostBreakdown>? Type1155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AudioFormat? Type1156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AudioFormatFormat? Type1157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AudioFormatContainer? Type1158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiWebsocketTransport? Type1159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiWebsocketTransportConversationType? Type1160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiWebsocketTransportProvider? Type1161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiWebCallTransport? Type1162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiWebCallTransportConversationType? Type1163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiWebCallTransportProvider? Type1164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioTransport? Type1165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioTransportConversationType? Type1166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioTransportProvider? Type1167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TelnyxTransport? Type1168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TelnyxTransportConversationType? Type1169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TelnyxTransportProvider? Type1170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSipTransport? Type1171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSipTransportConversationType? Type1172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSipTransportProvider? Type1173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonageTransport? Type1174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonageTransportConversationType? Type1175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonageTransportProvider? Type1176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransientTwilioPhoneNumber? Type1177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.PhoneNumberHookCallRinging, global::Vapi.PhoneNumberHookCallEnding>>? Type1178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.PhoneNumberHookCallRinging, global::Vapi.PhoneNumberHookCallEnding>? Type1179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberHookCallRinging? Type1180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberHookCallEnding? Type1181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalysisCostBreakdown? Type1182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CostBreakdown? Type1183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Analysis? Type1184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MonitorResult? Type1185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Monitor? Type1186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.MonitorResult>? Type1187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SkippedStructuredOutput? Type1188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferArtifact? Type1189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferArtifactMode? Type1190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferArtifactStatus? Type1191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.UserMessage, global::Vapi.SystemMessage, global::Vapi.BotMessage, global::Vapi.ToolCallMessage, global::Vapi.ToolCallResultMessage>>? Type1192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.UserMessage, global::Vapi.SystemMessage, global::Vapi.BotMessage, global::Vapi.ToolCallMessage, global::Vapi.ToolCallResultMessage>? Type1193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Mono? Type1194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Recording? Type1195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NodeArtifact? Type1196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantActivation? Type1197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveReasonerStepLatency? Type1198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveReasonerStepLatencyOutcome? Type1199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveToolLatency? Type1200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveToolLatencyOutcome? Type1201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveHandoffLatency? Type1202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveHandoffLatencyOutcome? Type1203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GptLiveReasonerStepLatency>? Type1204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GptLiveToolLatency>? Type1205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveLatencyMetrics? Type1206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GptLiveHandoffLatency>? Type1207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GptLiveTurnLatency? Type1208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TurnLatency? Type1209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TurnLatencyUnmeasuredItem>? Type1210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TurnLatencyUnmeasuredItem? Type1211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PerformanceMetrics? Type1212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TurnLatency>? Type1213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Artifact? Type1214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Vapi.SkippedStructuredOutput>? Type1215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TransferArtifact>? Type1216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.NodeArtifact>? Type1217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantActivation>? Type1218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsent? Type1219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RecordingConsentType? Type1220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Compliance? Type1221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WorkflowOverrides? Type1222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomerDTO? Type1223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SchedulePlan? Type1224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Call? Type1225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallType? Type1226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TransportCost, global::Vapi.TranscriberCost, global::Vapi.ModelCost, global::Vapi.VoiceCost, global::Vapi.VapiCost, global::Vapi.VoicemailDetectionCost, global::Vapi.AnalysisCost, global::Vapi.KnowledgeBaseCost>? Type1227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseCost? Type1228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallPhoneCallProvider? Type1229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallPhoneCallTransport? Type1230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallStatus? Type1231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallEndedReason? Type1232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.VapiWebsocketTransport, global::Vapi.VonageTransport, global::Vapi.TwilioTransport, global::Vapi.VapiSipTransport, global::Vapi.TelnyxTransport, global::Vapi.VapiWebCallTransport>? Type1233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallBatchError? Type1234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallBatchResponse? Type1235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Call>? Type1236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallBatchError>? Type1237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSpeechWordAlignmentTiming? Type1238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSpeechWordAlignmentTimingType? Type1239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type1240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSpeechWordTimestamp? Type1241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSpeechWordProgressTiming? Type1242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantSpeechWordProgressTimingType? Type1243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AssistantSpeechWordTimestamp>? Type1244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferPhoneNumberHookAction? Type1245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferPhoneNumberHookActionType? Type1246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SayPhoneNumberHookAction? Type1247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SayPhoneNumberHookActionType? Type1248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberCallRingingHookFilter? Type1249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberCallRingingHookFilterType? Type1250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberCallRingingHookFilterKey? Type1251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberHookCallRingingOn? Type1252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.PhoneNumberCallRingingHookFilter>? Type1253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.TransferPhoneNumberHookAction, global::Vapi.SayPhoneNumberHookAction>>? Type1254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TransferPhoneNumberHookAction, global::Vapi.SayPhoneNumberHookAction>? Type1255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberCallEndingHookFilter? Type1256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberCallEndingHookFilterType? Type1257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberCallEndingHookFilterKey? Type1258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.PhoneNumberCallEndingHookFilterOneOfItem>? Type1259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberCallEndingHookFilterOneOfItem? Type1260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberHookCallEndingOn? Type1261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.PhoneNumberCallEndingHookFilter>? Type1262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ImportTwilioPhoneNumberDTO? Type1263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCallDTO? Type1264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateCustomerDTO>? Type1265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputFilterDTO? Type1266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallPaginatedResponse? Type1267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOutboundCallDTO? Type1268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebCallDTO? Type1269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebCallDTOVideoRecordingStartMode? Type1270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCallDTO? Type1271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeleteCallDTO? Type1272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardApiErrorDTO? Type1273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAssistantReferenceDTO? Type1274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalDefinitionDTO? Type1275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalSummaryDTO? Type1276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type1277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAssistantOverviewDTO? Type1278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIntakeCoverageDTO? Type1279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIntakeCoverageDTODeliveryMode? Type1280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIntakeCoverageDTOEndToEndCoverage? Type1281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalGapsDTO? Type1282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardClassificationCoverageDTO? Type1283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAssignmentCoverageDTO? Type1284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardDiscoveryCoverageDTO? Type1285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardSweepCoverageDTO? Type1286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardSweepCoverageDTOState? Type1287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardCoverageDTO? Type1288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAssistantListResponseDTO? Type1289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardAssistantOverviewDTO>? Type1290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalOptionDTO? Type1291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAssistantGoalsDTO? Type1292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardGoalOptionDTO>? Type1293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAssistantGoalsResponseDTO? Type1294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardAssistantGoalsDTO>? Type1295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalDailyDTO? Type1296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardWindowDTO? Type1297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardSeriesPageDTO? Type1298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalVersionSummaryDTO? Type1299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAssistantSummaryResponseDTO? Type1300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardGoalDailyDTO>? Type1301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardGoalVersionSummaryDTO>? Type1302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalCallIssueDTO? Type1303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalCallDTO? Type1304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalCallDTOProcessingState? Type1305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalCallDTOGoalOutcome? Type1306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardGoalCallIssueDTO>? Type1307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardGoalCallsResponseDTO? Type1308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardGoalCallDTO>? Type1309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeveloperMessageRole? Type1310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallFunction? Type1311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCall? Type1312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageRole? Type1313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolCall>? Type1314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolMessageRole? Type1315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionCall? Type1316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Chat? Type1317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.ModelCost, global::Vapi.ChatCost>>? Type1318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ModelCost, global::Vapi.ChatCost>? Type1319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioSMSChatTransport? Type1320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioSMSChatTransportConversationType? Type1321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioSMSChatTransportType? Type1322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateChatDTO? Type1323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetChatPaginatedDTO? Type1324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetChatPaginatedDTOSortOrder? Type1325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetChatPaginatedDTOSortBy? Type1326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatPaginatedResponse? Type1327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Chat>? Type1328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateChatStreamResponse? Type1329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIResponsesRequest? Type1330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatAssistantOverrides? Type1331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebCustomerDTO? Type1332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWebChatDTO? Type1333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WebChat? Type1334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAIWebChatRequest? Type1335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportChatDTO? Type1336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportChatDTOColumns? Type1337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportChatDTOFormat? Type1338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportChatDTOSortOrder? Type1339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportChatDTOSortBy? Type1340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseOutputText? Type1341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseOutputTextType? Type1342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseOutputMessage? Type1343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ResponseOutputText>? Type1344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseOutputMessageRole? Type1345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseOutputMessageStatus? Type1346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseOutputMessageType? Type1347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseObject? Type1348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseObjectObject? Type1349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseObjectStatus? Type1350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ResponseOutputMessage>? Type1351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseTextDeltaEvent? Type1352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseTextDeltaEventType? Type1353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseTextDoneEvent? Type1354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseTextDoneEventType? Type1355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseCompletedEvent? Type1356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseCompletedEventType? Type1357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseErrorEvent? Type1358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ResponseErrorEventType? Type1359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DialPlanEntry? Type1360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignPredialPlan? Type1361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCampaignDTO? Type1362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.DialPlanEntry>? Type1363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateCampaignDTOServerMessage>? Type1364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCampaignDTOServerMessage? Type1365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Campaign? Type1366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignStatus? Type1367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignEndedReason? Type1368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CampaignServerMessage>? Type1369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignServerMessage? Type1370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignPaginatedResponse? Type1371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Campaign>? Type1372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignContactCounters? Type1373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignCallMetrics? Type1374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignSummary? Type1375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignSummaryStatus? Type1376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignSummaryEndedReason? Type1377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CampaignSummaryServerMessage>? Type1378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignSummaryServerMessage? Type1379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignSummaryPaginatedResponse? Type1380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CampaignSummary>? Type1381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCampaignDTO? Type1382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCampaignDTOStatus? Type1383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignContactWithOutcome? Type1384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignContactWithOutcomeStatus? Type1385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignContactPaginatedResponse? Type1386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CampaignContactWithOutcome>? Type1387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayTargetAssistant? Type1388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayTargetAssistantType? Type1389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayTargetSquad? Type1390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayTargetSquadType? Type1391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayTargetOptions? Type1392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayTargetOptionsType? Type1393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayCommandSay? Type1394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayCommandSayType? Type1395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayCommandNote? Type1396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayCommandNoteType? Type1397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayCommandOptions? Type1398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayCommandOptionsType? Type1399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayRequest? Type1400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.RelayTargetAssistant, global::Vapi.RelayTargetSquad>? Type1401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.RelayCommandSay, global::Vapi.RelayCommandNote>>? Type1402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.RelayCommandSay, global::Vapi.RelayCommandNote>? Type1403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayResponse? Type1404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RelayResponseStatus? Type1405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Session? Type1406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.ModelCost, global::Vapi.AnalysisCost, global::Vapi.SessionCost>>? Type1407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ModelCost, global::Vapi.AnalysisCost, global::Vapi.SessionCost>? Type1408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionCost? Type1409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionStatus? Type1410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSessionDTO? Type1411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSessionDTOStatus? Type1412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSessionDTO? Type1413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSessionDTOStatus? Type1414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetSessionPaginatedDTO? Type1415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetSessionPaginatedDTOSortOrder? Type1416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetSessionPaginatedDTOSortBy? Type1417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionPaginatedResponse? Type1418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Session>? Type1419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportSessionDTO? Type1420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportSessionDTOColumns? Type1421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportSessionDTOFormat? Type1422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportSessionDTOSortOrder? Type1423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ExportSessionDTOSortBy? Type1424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationIdentitySource? Type1425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationIdentitySourceType? Type1426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationTarget? Type1427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocation? Type1428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationAllocationIntent? Type1429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationActorType? Type1430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TrafficAllocationTarget>? Type1431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTrafficAllocationTargetDTO? Type1432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTrafficAllocationDTO? Type1433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTrafficAllocationDTOAllocationIntent? Type1434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CreateTrafficAllocationTargetDTO>? Type1435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetTrafficAllocationLatestDTO? Type1436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetTrafficAllocationPaginatedDTO? Type1437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetTrafficAllocationPaginatedDTOSortOrder? Type1438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationPaginatedResponse? Type1439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TrafficAllocation>? Type1440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationLatestResponseDTO? Type1441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationStaleConflictResponseDTO? Type1442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationStaleConflictResponseDTOError? Type1443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetTrafficTabMetricsDTO? Type1444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetTrafficTabMetricsDTOBucket? Type1445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabMetricsWindowDTO? Type1446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabMetricsWindowDTOBucket? Type1447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabDurationSecondsDTO? Type1448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabCostBreakdownPerMinuteDTO? Type1449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabCostPerMinuteDTO? Type1450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabLatencyStatsDTO? Type1451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabLatencyMsDTO? Type1452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabEndedReasonCountDTO? Type1453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabTimeseriesPointDTO? Type1454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabStructuredOutputNumericDTO? Type1455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabStructuredOutputValueCountDTO? Type1456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabStructuredOutputDTO? Type1457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabStructuredOutputDTOType? Type1458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TrafficTabStructuredOutputValueCountDTO>? Type1459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabVersionMetricsDTO? Type1460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TrafficTabEndedReasonCountDTO>? Type1461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TrafficTabTimeseriesPointDTO>? Type1462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TrafficTabStructuredOutputDTO>? Type1463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficTabMetricsDTO? Type1464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TrafficTabVersionMetricsDTO>? Type1465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ByoPhoneNumber? Type1466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ByoPhoneNumberProvider? Type1467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ByoPhoneNumberStatus? Type1468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioPhoneNumber? Type1469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioPhoneNumberProvider? Type1470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioPhoneNumberStatus? Type1471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonagePhoneNumber? Type1472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonagePhoneNumberProvider? Type1473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonagePhoneNumberStatus? Type1474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipAuthentication? Type1475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiPhoneNumber? Type1476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiPhoneNumberProvider? Type1477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiPhoneNumberStatus? Type1478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TelnyxPhoneNumber? Type1479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TelnyxPhoneNumberProvider? Type1480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TelnyxPhoneNumberStatus? Type1481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateByoPhoneNumberDTO? Type1482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateByoPhoneNumberDTOProvider? Type1483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTwilioPhoneNumberDTO? Type1484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTwilioPhoneNumberDTOProvider? Type1485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVonagePhoneNumberDTO? Type1486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVonagePhoneNumberDTOProvider? Type1487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVapiPhoneNumberDTO? Type1488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateVapiPhoneNumberDTOProvider? Type1489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTelnyxPhoneNumberDTO? Type1490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTelnyxPhoneNumberDTOProvider? Type1491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateByoPhoneNumberDTO? Type1492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateByoPhoneNumberDTOProvider? Type1493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTwilioPhoneNumberDTO? Type1494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTwilioPhoneNumberDTOProvider? Type1495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVonagePhoneNumberDTO? Type1496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVonagePhoneNumberDTOProvider? Type1497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVapiPhoneNumberDTO? Type1498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVapiPhoneNumberDTOProvider? Type1499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTelnyxPhoneNumberDTO? Type1500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTelnyxPhoneNumberDTOProvider? Type1501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ImportVonagePhoneNumberDTO? Type1502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberPaginatedResponse? Type1503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.ByoPhoneNumber, global::Vapi.TwilioPhoneNumber, global::Vapi.VonagePhoneNumber, global::Vapi.VapiPhoneNumber, global::Vapi.TelnyxPhoneNumber>>? Type1504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ByoPhoneNumber, global::Vapi.TwilioPhoneNumber, global::Vapi.VonagePhoneNumber, global::Vapi.VapiPhoneNumber, global::Vapi.TelnyxPhoneNumber>? Type1505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ApiRequestTool? Type1506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ApiRequestToolType? Type1507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ApiRequestToolMethod? Type1508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CodeToolEnvironmentVariable? Type1509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CodeTool? Type1510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CodeToolType? Type1511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CodeToolEnvironmentVariable>? Type1512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DtmfTool? Type1513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DtmfToolType? Type1514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EndCallTool? Type1515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EndCallToolType? Type1516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionTool? Type1517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionToolType? Type1518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseToolFunction? Type1519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseTool? Type1520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseToolType? Type1521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GhlTool? Type1522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GhlToolType? Type1523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeTool? Type1524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeToolType? Type1525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferCallTool? Type1526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TransferCallToolType? Type1527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffTool? Type1528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HandoffToolType? Type1529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OutputTool? Type1530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OutputToolType? Type1531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashTool? Type1532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashToolType? Type1533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashToolSubType? Type1534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashToolName? Type1535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerTool? Type1536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerToolType? Type1537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerToolSubType? Type1538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerToolName? Type1539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorTool? Type1540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorToolType? Type1541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorToolSubType? Type1542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorToolName? Type1543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.QueryTool? Type1544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.QueryToolType? Type1545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCreateEventTool? Type1546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCreateEventToolType? Type1547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsRowAppendTool? Type1548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsRowAppendToolType? Type1549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCheckAvailabilityTool? Type1550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCheckAvailabilityToolType? Type1551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SlackSendMessageTool? Type1552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SlackSendMessageToolType? Type1553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmsTool? Type1554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmsToolType? Type1555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.McpTool? Type1556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.McpToolType? Type1557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarAvailabilityTool? Type1558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarAvailabilityToolType? Type1559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarEventCreateTool? Type1560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarEventCreateToolType? Type1561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactCreateTool? Type1562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactCreateToolType? Type1563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactGetTool? Type1564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactGetToolType? Type1565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipRequestTool? Type1566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipRequestToolType? Type1567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SipRequestToolVerb? Type1568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, global::Vapi.JsonSchema>? Type1569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoicemailTool? Type1570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoicemailToolType? Type1571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateApiRequestToolDTOType? Type1572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateApiRequestToolDTOMethod? Type1573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCodeToolDTOType? Type1574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOutputToolDTO? Type1575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOutputToolDTOType? Type1576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBashToolDTOType? Type1577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBashToolDTOSubType? Type1578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBashToolDTOName? Type1579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateComputerToolDTOType? Type1580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateComputerToolDTOSubType? Type1581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateComputerToolDTOName? Type1582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTextEditorToolDTOType? Type1583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTextEditorToolDTOSubType? Type1584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTextEditorToolDTOName? Type1585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSmsToolDTOType? Type1586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSipRequestToolDTOType? Type1587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSipRequestToolDTOVerb? Type1588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateApiRequestToolDTO? Type1589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateApiRequestToolDTOType? Type1590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateApiRequestToolDTOMethod? Type1591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCodeToolDTO? Type1592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCodeToolDTOType? Type1593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDtmfToolDTO? Type1594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDtmfToolDTOType? Type1595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateEndCallToolDTO? Type1596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateEndCallToolDTOType? Type1597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateFunctionToolDTO? Type1598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateFunctionToolDTOType? Type1599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateKnowledgeBaseToolDTO? Type1600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateKnowledgeBaseToolDTOType? Type1601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGhlToolDTO? Type1602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGhlToolDTOType? Type1603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMakeToolDTO? Type1604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMakeToolDTOType? Type1605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateHandoffToolDTO? Type1606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateHandoffToolDTOType? Type1607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTransferCallToolDTO? Type1608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTransferCallToolDTOType? Type1609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOutputToolDTO? Type1610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOutputToolDTOType? Type1611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBashToolDTO? Type1612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBashToolDTOType? Type1613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBashToolDTOSubType? Type1614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBashToolDTOName? Type1615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateComputerToolDTO? Type1616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateComputerToolDTOType? Type1617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateComputerToolDTOSubType? Type1618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateComputerToolDTOName? Type1619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTextEditorToolDTO? Type1620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTextEditorToolDTOType? Type1621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTextEditorToolDTOSubType? Type1622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTextEditorToolDTOName? Type1623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateQueryToolDTO? Type1624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateQueryToolDTOType? Type1625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarCreateEventToolDTO? Type1626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarCreateEventToolDTOType? Type1627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleSheetsRowAppendToolDTO? Type1628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleSheetsRowAppendToolDTOType? Type1629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarCheckAvailabilityToolDTO? Type1630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarCheckAvailabilityToolDTOType? Type1631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSlackSendMessageToolDTO? Type1632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSlackSendMessageToolDTOType? Type1633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSmsToolDTO? Type1634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSmsToolDTOType? Type1635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMcpToolDTO? Type1636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMcpToolDTOType? Type1637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelCalendarAvailabilityToolDTO? Type1638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelCalendarAvailabilityToolDTOType? Type1639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelCalendarEventCreateToolDTO? Type1640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelCalendarEventCreateToolDTOType? Type1641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelContactCreateToolDTO? Type1642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelContactCreateToolDTOType? Type1643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelContactGetToolDTO? Type1644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelContactGetToolDTOType? Type1645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSipRequestToolDTO? Type1646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSipRequestToolDTOType? Type1647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSipRequestToolDTOVerb? Type1648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVoicemailToolDTO? Type1649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVoicemailToolDTOType? Type1650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolVersion? Type1651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolVersionPaginatedMetadata? Type1652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolVersionPaginatedResponse? Type1653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolVersion>? Type1654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolDraft? Type1655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolDraftType? Type1656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolDraftMethod? Type1657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolDraftVerb? Type1658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolDraftDTO? Type1659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolDraftDTOType? Type1660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolDraftDTOMethod? Type1661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolDraftDTOVerb? Type1662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolDraftDTO? Type1663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolDraftDTOType? Type1664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolDraftDTOMethod? Type1665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolDraftDTOVerb? Type1666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolDraftPaginatedMetadata? Type1667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolDraftPaginatedResponse? Type1668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolDraft>? Type1669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolDraftConflictResponseDTO? Type1670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetToolDraftsDTO? Type1671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolPinnedConflictResponseDTO? Type1672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolPinnedConflictResponseDTOError? Type1673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolWriteConflictResponseDTO? Type1674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolWriteConflictResponseDTOError? Type1675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolVersionMetadataDTO? Type1676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSkillDTO? Type1677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Skill? Type1678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SkillPaginatedResponse? Type1679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Skill>? Type1680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SkillUsageAssistantDTO? Type1681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SkillUsageResponseDTO? Type1682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SkillUsageAssistantDTO>? Type1683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSkillDTO? Type1684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SkillVersion? Type1685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SkillVersionPaginatedMetadata? Type1686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SkillVersionPaginatedResponse? Type1687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SkillVersion>? Type1688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSkillVersionMetadataDTO? Type1689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateFileDTO? Type1690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateFileDTOPurpose? Type1691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.File? Type1692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FileObject? Type1693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FileStatus? Type1694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateFileDTO? Type1695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilePaginatedResponse? Type1696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.File>? Type1697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomKnowledgeBase? Type1698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomKnowledgeBaseProvider? Type1699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomKnowledgeBaseDTO? Type1700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomKnowledgeBaseDTOProvider? Type1701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateKnowledgeBaseV2DTO? Type1702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseV2? Type1703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseV2File? Type1704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseV2FileStatus? Type1705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AttachKnowledgeBaseV2FileDTO? Type1706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateKnowledgeBaseV2DTO? Type1707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseV2WithFiles? Type1708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.KnowledgeBaseV2File>? Type1709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueDailyDTO? Type1710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueVersionDTO? Type1711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueCoverageDTO? Type1712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueCoverageDTOState? Type1713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueSummaryDTO? Type1714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueSummaryDTOStatus? Type1715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardIssueDailyDTO>? Type1716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardIssueVersionDTO>? Type1717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardFacetsDTO? Type1718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardFacetsDTOStatuse>? Type1719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardFacetsDTOStatuse? Type1720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueListResponseDTO? Type1721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardIssueSummaryDTO>? Type1722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueDefinitionDTO? Type1723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueDetailResponseDTO? Type1724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputRunResult? Type1725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputRunPreviewResponse? Type1726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputRerunResponse? Type1727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutput? Type1728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputType? Type1729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputPaginatedResponse? Type1730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.StructuredOutput>? Type1731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateStructuredOutputDTO? Type1732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateStructuredOutputDTOType? Type1733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputRunDTO? Type1734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TesterPlan? Type1735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuitePhoneNumber? Type1736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuitePhoneNumberProvider? Type1737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TargetPlan? Type1738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuite? Type1739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuitesPaginatedResponse? Type1740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TestSuite>? Type1741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTestSuiteDto? Type1742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTestSuiteDto? Type1743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteTestVoice? Type1744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TestSuiteTestScorerAI>? Type1745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteTestScorerAI? Type1746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteTestVoiceType? Type1747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteTestChat? Type1748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteTestChatType? Type1749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTestSuiteTestVoiceDto? Type1750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTestSuiteTestVoiceDtoType? Type1751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTestSuiteTestChatDto? Type1752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTestSuiteTestChatDtoType? Type1753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTestSuiteTestVoiceDto? Type1754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTestSuiteTestVoiceDtoType? Type1755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTestSuiteTestChatDto? Type1756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTestSuiteTestChatDtoType? Type1757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteTestScorerAIType? Type1758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteTestsPaginatedResponse? Type1759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.TestSuiteTestVoice, global::Vapi.TestSuiteTestChat>>? Type1760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.TestSuiteTestVoice, global::Vapi.TestSuiteTestChat>? Type1761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunScorerAI? Type1762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunScorerAIType? Type1763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunScorerAIResult? Type1764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunTestAttemptCall? Type1765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunTestAttemptMetadata? Type1766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunTestAttempt? Type1767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TestSuiteRunScorerAI>? Type1768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunTestResult? Type1769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TestSuiteRunTestAttempt>? Type1770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRun? Type1771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunStatus? Type1772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TestSuiteRunTestResult>? Type1773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TestSuiteRunsPaginatedResponse? Type1774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TestSuiteRun>? Type1775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTestSuiteRunDto? Type1776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTestSuiteRunDto? Type1777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePersonalityDTO? Type1778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Personality? Type1779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePersonalityDTO? Type1780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PersonalityInUseConflictResponseDTO? Type1781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PersonalityInUseConflictResponseDTOError? Type1782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationHookInclude? Type1783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationHookWebhookAction? Type1784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationHookWebhookActionType? Type1785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationHookCallStarted? Type1786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationHookCallStartedOn? Type1787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationHookWebhookAction>? Type1788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationHookCallEnded? Type1789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationHookCallEndedOn? Type1790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvaluationPlanItem? Type1791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvaluationPlanItemMetric? Type1792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvaluationPlanItemComparator? Type1793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<double?, string, bool?>? Type1794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScenarioToolMock? Type1795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LatencyExpectation? Type1796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LatencyExpectationMetric? Type1797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LatencyExpectationAggregation? Type1798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptKeyValue? Type1799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptAnswerKey? Type1800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TranscriptKeyValue>? Type1801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptReplay? Type1802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateScenarioDTO? Type1803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.EvaluationPlanItem>? Type1804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>>? Type1805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>? Type1806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ScenarioToolMock>? Type1807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.LatencyExpectation>? Type1808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Scenario? Type1809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateScenarioDTO? Type1810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScenarioInUseConflictResponseDTO? Type1811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScenarioInUseConflictResponseDTOError? Type1812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunSimulationEntry? Type1813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunSimulationEntryType? Type1814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunSuiteEntry? Type1815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunSuiteEntryType? Type1816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunTargetAssistant? Type1817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunTargetAssistantType? Type1818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunTargetSquad? Type1819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunTargetSquadType? Type1820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunTransportConfiguration? Type1821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunTransportConfigurationProvider? Type1822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSimulationRunDTO? Type1823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.SimulationRunSimulationEntry, global::Vapi.SimulationRunSuiteEntry>>? Type1824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SimulationRunSimulationEntry, global::Vapi.SimulationRunSuiteEntry>? Type1825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SimulationRunTargetAssistant, global::Vapi.SimulationRunTargetSquad>? Type1826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemCounts? Type1827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSimulationRunResponse? Type1828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSimulationRunResponseStatus? Type1829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunPaymentRequiredResponse? Type1830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunPaymentRequiredResponseReason? Type1831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRun? Type1832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunStatus? Type1833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunListSource? Type1834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunListSourceType? Type1835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunListSummary? Type1836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunListItem? Type1837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunListItemStatus? Type1838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunsPaginatedResponse? Type1839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationRunListItem>? Type1840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemCallMonitor? Type1841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemCallMetadata? Type1842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemMetadata? Type1843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputEvaluationResult? Type1844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputEvaluationResultComparator? Type1845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LatencyMetrics? Type1846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LatencyEvaluationResult? Type1847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LatencyEvaluationResultMetric? Type1848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LatencyEvaluationResultAggregation? Type1849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptKeyValueResult? Type1850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptKeyValueResultVerdict? Type1851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptMetricEvaluationResult? Type1852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptMetricEvaluationResultMetric? Type1853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptMetricEvaluationResultComparator? Type1854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TranscriptEvaluationResult? Type1855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TranscriptKeyValueResult>? Type1856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.TranscriptMetricEvaluationResult>? Type1857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemResults? Type1858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Vapi.SimulationRunItemResultsStructuredOutputs2>? Type1859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemResultsStructuredOutputs2? Type1860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Vapi.SimulationRunItemResultsSkippedStructuredOutputs2>? Type1861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemResultsSkippedStructuredOutputs2? Type1862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemResultsSkippedStructuredOutputsReason? Type1863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.StructuredOutputEvaluationResult>? Type1864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.LatencyEvaluationResult>? Type1865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemImprovementSuggestion? Type1866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemImprovements? Type1867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationRunItemImprovementSuggestion>? Type1868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunConfiguration? Type1869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItem? Type1870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemStatus? Type1871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunItemsPaginatedResponse? Type1872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationRunItem>? Type1873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationSuiteTargetAssignment? Type1874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationSuiteTargetAssignmentTargetType? Type1875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSimulationSuiteDTO? Type1876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationSuiteTargetAssignment>? Type1877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationSuite? Type1878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationSuitesPaginatedResponse? Type1879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationSuite>? Type1880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSimulationSuiteDTO? Type1881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GenerateScenariosDTO? Type1882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GeneratedScenario? Type1883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GeneratedScenarioCategory? Type1884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GenerateScenariosResponse? Type1885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GeneratedScenario>? Type1886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingErrorDTO? Type1887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingErrorDTOCode? Type1888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingRequirementDTO? Type1889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingRequirementDTOTag? Type1890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingOpenQuestionDTO? Type1891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingRequirementsDraftDTO? Type1892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationOnboardingRequirementDTO>? Type1893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationOnboardingOpenQuestionDTO>? Type1894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingRequirementsCreateDTO? Type1895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteCreateDTO? Type1896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteRefDTO? Type1897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteSimulationDTO? Type1898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingCoverageGapDTO? Type1899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingCoverageGapDTOReason? Type1900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteCoverageDTO? Type1901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationOnboardingCoverageGapDTO>? Type1902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteDocsDTO? Type1903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingToolGapDTO? Type1904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingToolGapDTOReason? Type1905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteViewDTO? Type1906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationOnboardingSuiteSimulationDTO>? Type1907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationOnboardingToolGapDTO>? Type1908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteEditDTO? Type1909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingSuiteUpdateDTO? Type1910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationOnboardingSuiteEditDTO>? Type1911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSimulationDTO? Type1912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Simulation? Type1913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationConcurrencyResponse? Type1914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSimulationDTO? Type1915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BarInsightMetadata? Type1916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightTimeRangeWithStep? Type1917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightTimeRangeWithStepStep? Type1918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BarInsight? Type1919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BarInsightType? Type1920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.InsightFormula>? Type1921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightFormula? Type1922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BarInsightGroupBy? Type1923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStringTypeColumn? Type1924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithNumberTypeColumn? Type1925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumn? Type1926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnEventsTable? Type1927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightTimeRange? Type1928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PieInsight? Type1929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PieInsightType? Type1930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PieInsightGroupBy? Type1931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LineInsightMetadata? Type1932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LineInsight? Type1933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LineInsightType? Type1934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LineInsightGroupBy? Type1935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextInsight? Type1936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextInsightType? Type1937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBarInsightFromCallTableDTO? Type1938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBarInsightFromCallTableDTOType? Type1939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBarInsightFromCallTableDTOGroupBy? Type1940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePieInsightFromCallTableDTO? Type1941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePieInsightFromCallTableDTOType? Type1942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePieInsightFromCallTableDTOGroupBy? Type1943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateLineInsightFromCallTableDTO? Type1944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateLineInsightFromCallTableDTOType? Type1945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateLineInsightFromCallTableDTOGroupBy? Type1946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTextInsightFromCallTableDTO? Type1947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTextInsightFromCallTableDTOType? Type1948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBarInsightFromCallTableDTO? Type1949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBarInsightFromCallTableDTOType? Type1950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBarInsightFromCallTableDTOGroupBy? Type1951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePieInsightFromCallTableDTO? Type1952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePieInsightFromCallTableDTOType? Type1953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreatePieInsightFromCallTableDTOGroupBy? Type1954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateLineInsightFromCallTableDTO? Type1955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateLineInsightFromCallTableDTOType? Type1956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateLineInsightFromCallTableDTOGroupBy? Type1957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTextInsightFromCallTableDTO? Type1958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTextInsightFromCallTableDTOType? Type1959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStringTypeColumnType? Type1960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStringTypeColumnTable? Type1961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStringTypeColumnOnCallTable? Type1962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStringArrayTypeColumnOnCallTable? Type1963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterNumberTypeColumnOnCallTable? Type1964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterNumberArrayTypeColumnOnCallTable? Type1965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterDateTypeColumnOnCallTable? Type1966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStructuredOutputColumnOnCallTable? Type1967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStringTypeColumnColumn? Type1968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStringTypeColumnOperation? Type1969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnType? Type1970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnTable? Type1971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnColumn? Type1972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithNumberTypeColumnOperation? Type1973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnType? Type1974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnTable? Type1975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnColumn? Type1976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnCallTableWithStructuredOutputColumnOperation? Type1977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnEventsTableType? Type1978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnEventsTableTable? Type1979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnEventsTableOn? Type1980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JSONQueryOnEventsTableOperation? Type1981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>>? Type1982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>? Type1983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EventsTableStringCondition? Type1984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EventsTableNumberCondition? Type1985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EventsTableBooleanCondition? Type1986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStringTypeColumnOnCallTableColumn? Type1987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStringTypeColumnOnCallTableOperator? Type1988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterNumberTypeColumnOnCallTableColumn? Type1989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterNumberTypeColumnOnCallTableOperator? Type1990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterDateTypeColumnOnCallTableColumn? Type1991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterDateTypeColumnOnCallTableOperator? Type1992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStructuredOutputColumnOnCallTableColumn? Type1993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStructuredOutputColumnOnCallTableOperator? Type1994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStringArrayTypeColumnOnCallTableColumn? Type1995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterStringArrayTypeColumnOnCallTableOperator? Type1996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterNumberArrayTypeColumnOnCallTableColumn? Type1997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FilterNumberArrayTypeColumnOnCallTableOperator? Type1998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EventsTableStringConditionOperator? Type1999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EventsTableNumberConditionOperator? Type2000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EventsTableBooleanConditionOperator? Type2001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BarInsightFromCallTable? Type2002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BarInsightFromCallTableType? Type2003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BarInsightFromCallTableGroupBy? Type2004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PieInsightFromCallTable? Type2005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PieInsightFromCallTableType? Type2006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PieInsightFromCallTableGroupBy? Type2007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LineInsightFromCallTable? Type2008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LineInsightFromCallTableType? Type2009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LineInsightFromCallTableGroupBy? Type2010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextInsightFromCallTable? Type2011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextInsightFromCallTableType? Type2012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightRunFormatPlan? Type2013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightRunFormatPlanFormat? Type2014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightRunDTO? Type2015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightRunResponse? Type2016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Insight? Type2017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightType? Type2018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightPaginatedResponse? Type2019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Insight>? Type2020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardLayout? Type2021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Board? Type2022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.OneOf<global::Vapi.BoardInsightItem, global::Vapi.BoardMetricWidgetItem>>? Type2023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.BoardInsightItem, global::Vapi.BoardMetricWidgetItem>? Type2024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardInsightItem? Type2025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardMetricWidgetItem? Type2026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardItemPosition? Type2027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardItemSize? Type2028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardInsightItemType? Type2029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardMetricWidgetItemType? Type2030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateBoardDTO? Type2031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateBoardDTO? Type2032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardPaginatedResponse? Type2033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Board>? Type2034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEvalDTO? Type2035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalAssistantMessageMock? Type2036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalSystemMessageMock? Type2037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalToolResponseMessageMock? Type2038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalToolResponseMessageEvaluation? Type2039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalUserMessageMock? Type2040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalAssistantMessageEvaluation? Type2041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEvalDTOType? Type2042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Eval? Type2043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalType? Type2044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalModelListOptions? Type2045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalModelListOptionsProvider? Type2046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalUserEditable? Type2047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalUserEditableType? Type2048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalAssistantMessageMockToolCall? Type2049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalAssistantMessageMockRole? Type2050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ChatEvalAssistantMessageMockToolCall>? Type2051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalSystemMessageMockRole? Type2052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalToolResponseMessageMockRole? Type2053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalUserMessageMockRole? Type2054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageEvaluationContinuePlan? Type2055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalAssistantMessageEvaluationRole? Type2056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AssistantMessageJudgePlanExact, global::Vapi.AssistantMessageJudgePlanRegex, global::Vapi.AssistantMessageJudgePlanAI>? Type2057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageJudgePlanExact? Type2058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageJudgePlanRegex? Type2059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageJudgePlanAI? Type2060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalOpenAIModel? Type2061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalOpenAIModelProvider? Type2062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalOpenAIModelModel? Type2063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalAnthropicModel? Type2064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalAnthropicModelProvider? Type2065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalAnthropicModelModel? Type2066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalAnthropicModelReasoningEffort? Type2067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalGoogleModel? Type2068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalGoogleModelProvider? Type2069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalGoogleModelModel? Type2070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalGroqModel? Type2071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalGroqModelProvider? Type2072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalGroqModelModel? Type2073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalCustomModel? Type2074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalCustomModelProvider? Type2075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.EvalOpenAIModel, global::Vapi.EvalAnthropicModel, global::Vapi.EvalGoogleModel, global::Vapi.EvalCustomModel>? Type2076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageJudgePlanAIType? Type2077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatEvalToolResponseMessageEvaluationRole? Type2078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageJudgePlanExactType? Type2079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantMessageJudgePlanRegexType? Type2080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetEvalPaginatedDTO? Type2081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetEvalPaginatedDTOSortOrder? Type2082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetEvalPaginatedDTOSortBy? Type2083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalPaginatedResponse? Type2084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Eval>? Type2085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateEvalDTO? Type2086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateEvalDTOType? Type2087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEvalRunDTO? Type2088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.EvalRunTargetAssistant, global::Vapi.EvalRunTargetSquad>? Type2089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunTargetAssistant? Type2090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunTargetSquad? Type2091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEvalRunDTOType? Type2092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunResult? Type2093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunResultStatus? Type2094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ChatEvalUserMessageMock, global::Vapi.ChatEvalSystemMessageMock, global::Vapi.ChatEvalToolResponseMessageMock, global::Vapi.ChatEvalAssistantMessageMock>? Type2095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRun? Type2096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunStatus? Type2097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunEndedReason? Type2098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.EvalRunResult>? Type2099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunType? Type2100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunPaginatedResponse? Type2101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.EvalRun>? Type2102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetEvalRunPaginatedDTO? Type2103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetEvalRunPaginatedDTOSortBy? Type2104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GetEvalRunPaginatedDTOSortOrder? Type2105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunTargetAssistantType? Type2106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalRunTargetSquadType? Type2107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Scorecard? Type2108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScorecardPaginatedResponse? Type2109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Scorecard>? Type2110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateScorecardDTO? Type2111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoalEvaluationCurrentDTO? Type2112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoalEvaluationCurrentDTOProcessingState? Type2113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoalEvaluationCurrentDTOGoalOutcome? Type2114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoalEvaluationCurrentCallResponseDTO? Type2115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoalEvaluationCurrentCallRequestDTO? Type2116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoalEvaluationCurrentBatchRequestDTO? Type2117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GoalEvaluationCurrentCallRequestDTO>? Type2118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoalEvaluationCurrentBatchResponseDTO? Type2119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GoalEvaluationCurrentCallResponseDTO>? Type2120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAffectedCallDTO? Type2121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAffectedCallDTOCallAvailability? Type2122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardAffectedCallsResponseDTO? Type2123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardAffectedCallDTO>? Type2124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardCallIssueDTO? Type2125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardCallIssueDTOStatus? Type2126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardCallResponseDTO? Type2127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardCallResponseDTOAssessmentState? Type2128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardCallIssueDTO>? Type2129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardTriageRequestDTO? Type2130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardTriageRequestDTOAction? Type2131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueReferenceDTO? Type2132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueReferenceDTOStatus? Type2133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueActivityDTO? Type2134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueActivityDTOAction? Type2135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallHealthDashboardIssueActivityListResponseDTO? Type2136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallHealthDashboardIssueActivityDTO>? Type2137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOrgDTO? Type2138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateOrgDTOChannel? Type2139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AutoReloadPlan? Type2140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InvoicePlan? Type2141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Subscription? Type2142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SubscriptionType? Type2143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SubscriptionStatus? Type2144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SubscriptionMinutesIncludedResetFrequency? Type2145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SubscriptionBillingCollectionMethod? Type2146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Org? Type2147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OrgChannel? Type2148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OrgConcurrencyLimitsDTO? Type2149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OrgApiLimitsDTO? Type2150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OrgLimitsResponseDTO? Type2151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOrgDTO? Type2152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOrgDTOChannel? Type2153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UserWithRole? Type2154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.UserWithRoleRole?, string>? Type2155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UserWithRoleRole? Type2156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InviteUserDTO? Type2157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.InviteUserDTORole?, string>? Type2158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InviteUserDTORole? Type2159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PendingInvitationDTO? Type2160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PendingInvitationsResponseDTO? Type2161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.PendingInvitationDTO>? Type2162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RevokeInvitationResponseDTO? Type2163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateUserRoleDTO? Type2164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.UpdateUserRoleDTORole?, string>? Type2165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateUserRoleDTORole? Type2166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.JwtResponse? Type2167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TokenRestrictions? Type2168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTokenDTO? Type2169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateTokenDTOTag? Type2170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Token? Type2171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TokenTag? Type2172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTokenDTO? Type2173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTokenDTOTag? Type2174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicCredential? Type2175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicCredentialProvider? Type2176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSStsAuthenticationArtifact? Type2177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSStsAssumeRoleUser? Type2178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSStsCredentials? Type2179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSStsAuthenticationSession? Type2180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockCredential? Type2181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockCredentialProvider? Type2182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnthropicBedrockCredentialRegion? Type2183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnyscaleCredential? Type2184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnyscaleCredentialProvider? Type2185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAICredential? Type2186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssemblyAICredentialProvider? Type2187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureCredential? Type2188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureCredentialProvider? Type2189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureCredentialService? Type2190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureCredentialRegion? Type2191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureOpenAICredential? Type2192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureOpenAICredentialProvider? Type2193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureOpenAICredentialRegion? Type2194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AzureOpenAICredentialModel>? Type2195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AzureOpenAICredentialModel? Type2196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ByoSipTrunkCredential? Type2197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ByoSipTrunkCredentialProvider? Type2198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaCredential? Type2199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaCredentialProvider? Type2200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CerebrasCredential? Type2201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CerebrasCredentialProvider? Type2202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CloudflareCredential? Type2203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CloudflareCredentialProvider? Type2204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Oauth2AuthenticationSession? Type2205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomLLMCredential? Type2206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomLLMCredentialProvider? Type2207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramCredential? Type2208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepgramCredentialProvider? Type2209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepInfraCredential? Type2210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepInfraCredentialProvider? Type2211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepSeekCredential? Type2212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.DeepSeekCredentialProvider? Type2213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsCredential? Type2214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsCredentialProvider? Type2215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsCredentialApiUrl? Type2216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GcpCredential? Type2217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GcpCredentialProvider? Type2218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaCredential? Type2219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GladiaCredentialProvider? Type2220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCredential? Type2221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCredentialProvider? Type2222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCredential? Type2223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCredentialProvider? Type2224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleVertexCredential? Type2225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleVertexCredentialProvider? Type2226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroqCredential? Type2227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GroqCredentialProvider? Type2228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HumeCredential? Type2229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HumeCredentialProvider? Type2230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InflectionAICredential? Type2231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InflectionAICredentialProvider? Type2232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LangfuseCredential? Type2233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LangfuseCredentialProvider? Type2234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LmntCredential? Type2235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LmntCredentialProvider? Type2236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeCredential? Type2237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeCredentialProvider? Type2238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MicrosoftCredential? Type2239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MicrosoftCredentialProvider? Type2240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MistralCredential? Type2241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MistralCredentialProvider? Type2242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NeuphonicCredential? Type2243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.NeuphonicCredentialProvider? Type2244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAICredential? Type2245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenAICredentialProvider? Type2246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenRouterCredential? Type2247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OpenRouterCredentialProvider? Type2248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PerplexityAICredential? Type2249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PerplexityAICredentialProvider? Type2250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTCredential? Type2251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PlayHTCredentialProvider? Type2252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAICredential? Type2253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RimeAICredentialProvider? Type2254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RunpodCredential? Type2255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.RunpodCredentialProvider? Type2256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WellSaidCredential? Type2257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WellSaidCredentialProvider? Type2258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.S3Credential? Type2259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.S3CredentialProvider? Type2260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.S3CompatibleBucketPlan? Type2261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.S3CompatibleStorageCredential? Type2262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.S3CompatibleStorageCredentialProvider? Type2263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmallestAICredential? Type2264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SmallestAICredentialProvider? Type2265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Reson8Credential? Type2266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Reson8CredentialProvider? Type2267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SonioxCredential? Type2268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SonioxCredentialProvider? Type2269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsCredential? Type2270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpeechmaticsCredentialProvider? Type2271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SupabaseCredential? Type2272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SupabaseCredentialProvider? Type2273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TavusCredential? Type2274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TavusCredentialProvider? Type2275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TogetherAICredential? Type2276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TogetherAICredentialProvider? Type2277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioCredential? Type2278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioCredentialProvider? Type2279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonageCredential? Type2280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VonageCredentialProvider? Type2281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WebhookCredential? Type2282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WebhookCredentialProvider? Type2283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AuthenticationPlan2? Type2284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WebhookCredentialAuthenticationPlanDiscriminator? Type2285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.WebhookCredentialAuthenticationPlanDiscriminatorType? Type2286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpkiPemPublicKeyConfig? Type2287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SpkiPemPublicKeyConfigFormat? Type2288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PublicKeyEncryptionPlan? Type2289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PublicKeyEncryptionPlanType? Type2290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PublicKeyEncryptionPlanAlgorithm? Type2291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PublicKeyEncryptionPlanPublicKeyDiscriminator? Type2292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PublicKeyEncryptionPlanPublicKeyDiscriminatorFormat? Type2293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomCredential? Type2294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomCredentialProvider? Type2295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AuthenticationPlan? Type2296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomCredentialAuthenticationPlanDiscriminator? Type2297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomCredentialAuthenticationPlanDiscriminatorType? Type2298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomCredentialEncryptionPlanDiscriminator? Type2299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CustomCredentialEncryptionPlanDiscriminatorType? Type2300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XAiCredential? Type2301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.XAiCredentialProvider? Type2302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarOAuth2ClientCredential? Type2303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarOAuth2ClientCredentialProvider? Type2304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarOAuth2AuthorizationCredential? Type2305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarOAuth2AuthorizationCredentialProvider? Type2306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsOAuth2AuthorizationCredential? Type2307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsOAuth2AuthorizationCredentialProvider? Type2308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SlackOAuth2AuthorizationCredential? Type2309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SlackOAuth2AuthorizationCredentialProvider? Type2310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelMCPCredential? Type2311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelMCPCredentialProvider? Type2312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InworldCredential? Type2313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InworldCredentialProvider? Type2314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EmailCredential? Type2315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EmailCredentialProvider? Type2316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SlackWebhookCredential? Type2317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SlackWebhookCredentialProvider? Type2318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCerebrasCredentialDTOProvider? Type2319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleCredentialDTOProvider? Type2320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoogleVertexCredentialDTOProvider? Type2321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateHumeCredentialDTOProvider? Type2322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateInflectionAICredentialDTOProvider? Type2323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMicrosoftCredentialDTOProvider? Type2324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateMistralCredentialDTOProvider? Type2325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateNeuphonicCredentialDTOProvider? Type2326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateWellSaidCredentialDTOProvider? Type2327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateS3CompatibleCredentialDTOProvider? Type2328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateReson8CredentialDTOProvider? Type2329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSonioxCredentialDTOProvider? Type2330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSpeechmaticsCredentialDTOProvider? Type2331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomCredentialDTOProvider? Type2332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AuthenticationPlan3? Type2333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomCredentialDTOAuthenticationPlanDiscriminator? Type2334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomCredentialDTOAuthenticationPlanDiscriminatorType? Type2335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomCredentialDTOEncryptionPlanDiscriminator? Type2336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateCustomCredentialDTOEncryptionPlanDiscriminatorType? Type2337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGoHighLevelMCPCredentialDTOProvider? Type2338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateInworldCredentialDTOProvider? Type2339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateEmailCredentialDTOProvider? Type2340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSlackWebhookCredentialDTOProvider? Type2341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAnthropicCredentialDTO? Type2342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAnthropicCredentialDTOProvider? Type2343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAnthropicBedrockCredentialDTO? Type2344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAnthropicBedrockCredentialDTOProvider? Type2345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAnthropicBedrockCredentialDTORegion? Type2346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAnyscaleCredentialDTO? Type2347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAnyscaleCredentialDTOProvider? Type2348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssemblyAICredentialDTO? Type2349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAssemblyAICredentialDTOProvider? Type2350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureCredentialDTO? Type2351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureCredentialDTOProvider? Type2352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureCredentialDTOService? Type2353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureCredentialDTORegion? Type2354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureOpenAICredentialDTO? Type2355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureOpenAICredentialDTOProvider? Type2356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureOpenAICredentialDTORegion? Type2357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.UpdateAzureOpenAICredentialDTOModel>? Type2358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateAzureOpenAICredentialDTOModel? Type2359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateByoSipTrunkCredentialDTO? Type2360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateByoSipTrunkCredentialDTOProvider? Type2361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCartesiaCredentialDTO? Type2362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCartesiaCredentialDTOProvider? Type2363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCerebrasCredentialDTO? Type2364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCerebrasCredentialDTOProvider? Type2365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCloudflareCredentialDTO? Type2366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCloudflareCredentialDTOProvider? Type2367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomLLMCredentialDTO? Type2368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomLLMCredentialDTOProvider? Type2369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDeepgramCredentialDTO? Type2370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDeepgramCredentialDTOProvider? Type2371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDeepInfraCredentialDTO? Type2372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDeepInfraCredentialDTOProvider? Type2373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDeepSeekCredentialDTO? Type2374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateDeepSeekCredentialDTOProvider? Type2375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateElevenLabsCredentialDTO? Type2376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateElevenLabsCredentialDTOProvider? Type2377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateElevenLabsCredentialDTOApiUrl? Type2378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGcpCredentialDTO? Type2379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGcpCredentialDTOProvider? Type2380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGladiaCredentialDTO? Type2381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGladiaCredentialDTOProvider? Type2382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelCredentialDTO? Type2383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelCredentialDTOProvider? Type2384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCredentialDTO? Type2385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCredentialDTOProvider? Type2386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleVertexCredentialDTO? Type2387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleVertexCredentialDTOProvider? Type2388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGroqCredentialDTO? Type2389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGroqCredentialDTOProvider? Type2390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateHumeCredentialDTO? Type2391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateHumeCredentialDTOProvider? Type2392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateInflectionAICredentialDTO? Type2393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateInflectionAICredentialDTOProvider? Type2394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateLangfuseCredentialDTO? Type2395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateLangfuseCredentialDTOProvider? Type2396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateLmntCredentialDTO? Type2397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateLmntCredentialDTOProvider? Type2398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMakeCredentialDTO? Type2399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMakeCredentialDTOProvider? Type2400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMicrosoftCredentialDTO? Type2401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMicrosoftCredentialDTOProvider? Type2402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMistralCredentialDTO? Type2403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateMistralCredentialDTOProvider? Type2404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateNeuphonicCredentialDTO? Type2405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateNeuphonicCredentialDTOProvider? Type2406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOpenAICredentialDTO? Type2407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOpenAICredentialDTOProvider? Type2408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOpenRouterCredentialDTO? Type2409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateOpenRouterCredentialDTOProvider? Type2410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePerplexityAICredentialDTO? Type2411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePerplexityAICredentialDTOProvider? Type2412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePlayHTCredentialDTO? Type2413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdatePlayHTCredentialDTOProvider? Type2414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateRimeAICredentialDTO? Type2415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateRimeAICredentialDTOProvider? Type2416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateRunpodCredentialDTO? Type2417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateRunpodCredentialDTOProvider? Type2418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWellSaidCredentialDTO? Type2419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWellSaidCredentialDTOProvider? Type2420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateS3CredentialDTO? Type2421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateS3CredentialDTOProvider? Type2422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateS3CompatibleBucketPlanDTO? Type2423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateS3CompatibleCredentialDTO? Type2424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateS3CompatibleCredentialDTOProvider? Type2425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTogetherAICredentialDTO? Type2426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTogetherAICredentialDTOProvider? Type2427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTwilioCredentialDTO? Type2428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateTwilioCredentialDTOProvider? Type2429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVonageCredentialDTO? Type2430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVonageCredentialDTOProvider? Type2431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWebhookCredentialDTO? Type2432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWebhookCredentialDTOProvider? Type2433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AuthenticationPlan7? Type2434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWebhookCredentialDTOAuthenticationPlanDiscriminator? Type2435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateWebhookCredentialDTOAuthenticationPlanDiscriminatorType? Type2436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomCredentialDTO? Type2437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomCredentialDTOProvider? Type2438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AuthenticationPlan4? Type2439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomCredentialDTOAuthenticationPlanDiscriminator? Type2440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomCredentialDTOAuthenticationPlanDiscriminatorType? Type2441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomCredentialDTOEncryptionPlanDiscriminator? Type2442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateCustomCredentialDTOEncryptionPlanDiscriminatorType? Type2443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateXAiCredentialDTO? Type2444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateXAiCredentialDTOProvider? Type2445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarOAuth2ClientCredentialDTO? Type2446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarOAuth2ClientCredentialDTOProvider? Type2447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarOAuth2AuthorizationCredentialDTO? Type2448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleCalendarOAuth2AuthorizationCredentialDTOProvider? Type2449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleSheetsOAuth2AuthorizationCredentialDTO? Type2450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoogleSheetsOAuth2AuthorizationCredentialDTOProvider? Type2451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSlackOAuth2AuthorizationCredentialDTO? Type2452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSlackOAuth2AuthorizationCredentialDTOProvider? Type2453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelMCPCredentialDTO? Type2454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateGoHighLevelMCPCredentialDTOProvider? Type2455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateInworldCredentialDTO? Type2456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateInworldCredentialDTOProvider? Type2457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateEmailCredentialDTO? Type2458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateEmailCredentialDTOProvider? Type2459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSlackWebhookCredentialDTO? Type2460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSlackWebhookCredentialDTOProvider? Type2461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateReson8CredentialDTO? Type2462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateReson8CredentialDTOProvider? Type2463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSonioxCredentialDTO? Type2464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateSonioxCredentialDTOProvider? Type2465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialSessionResponse? Type2466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialEndUser? Type2467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialSessionError? Type2468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialWebhookDTO? Type2469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialWebhookDTOType? Type2470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialWebhookDTOOperation? Type2471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialWebhookDTOAuthMode? Type2472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CredentialActionRequest? Type2473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HMACAuthenticationPlanType? Type2474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HMACAuthenticationPlanAlgorithm? Type2475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.HMACAuthenticationPlanSignatureEncoding? Type2476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BearerAuthenticationPlanType? Type2477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSIAMCredentialsAuthenticationPlanType? Type2478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AWSStsAuthenticationPlanType? Type2479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LangfuseServerProbeDTO? Type2480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.LangfuseServerProbeResponse? Type2481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolTemplateSetup? Type2482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeToolProviderDetails? Type2483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolTemplateSetup>? Type2484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeToolProviderDetailsType? Type2485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GhlToolProviderDetails? Type2486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GhlToolProviderDetailsType? Type2487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionToolProviderDetails? Type2488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionToolProviderDetailsType? Type2489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCreateEventToolProviderDetails? Type2490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCreateEventToolProviderDetailsType? Type2491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsRowAppendToolProviderDetails? Type2492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsRowAppendToolProviderDetailsType? Type2493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarAvailabilityToolProviderDetails? Type2494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarAvailabilityToolProviderDetailsType? Type2495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarEventCreateToolProviderDetails? Type2496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarEventCreateToolProviderDetailsType? Type2497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactCreateToolProviderDetails? Type2498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactCreateToolProviderDetailsType? Type2499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactGetToolProviderDetails? Type2500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactGetToolProviderDetailsType? Type2501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolTemplateMetadata? Type2502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolTemplateDTO? Type2503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolTemplateDTOVisibility? Type2504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolTemplateDTOType? Type2505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateToolTemplateDTOProvider? Type2506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Template? Type2507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TemplateVisibility? Type2508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TemplateType? Type2509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TemplateProvider? Type2510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolTemplateDTO? Type2511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolTemplateDTOVisibility? Type2512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolTemplateDTOType? Type2513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateToolTemplateDTOProvider? Type2514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoiceLibrary? Type2515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoiceLibraryGender? Type2516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SyncVoiceLibraryDTO? Type2517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SyncVoiceLibraryDTOProvider>? Type2518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SyncVoiceLibraryDTOProvider? Type2519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateSesameVoiceDTO? Type2520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.UpdateVoiceLibraryMetadataDTO? Type2521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailFixedResponseAction? Type2522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailFixedResponseActionType? Type2523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailFixedResponseActionMode? Type2524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRedirectAction? Type2525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRedirectActionType? Type2526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRedirectActionMode? Type2527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailEscalateAction? Type2528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailEscalateActionType? Type2529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailAuthoring? Type2530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailAuthoringMode? Type2531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGuardrailRuleDTO? Type2532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGuardrailRuleDTOSensitivity? Type2533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.OneOf<global::Vapi.GuardrailFixedResponseAction, global::Vapi.GuardrailRedirectAction>?, global::Vapi.GuardrailEscalateAction>? Type2534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.GuardrailFixedResponseAction, global::Vapi.GuardrailRedirectAction>? Type2535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRule? Type2536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRuleSensitivity? Type2537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRuleUsage? Type2538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRuleImpact? Type2539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GuardrailRuleUsage>? Type2540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRuleSnapshot? Type2541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRuleSnapshotSensitivity? Type2542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SaveGuardrailRuleDTO? Type2543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SaveGuardrailRuleDTOSensitivity? Type2544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRuleConflictResponseDTO? Type2545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRuleConflictResponseDTOError? Type2546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailRulesPage? Type2547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GuardrailRule>? Type2548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CreateGuardrailPackDTO? Type2549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailPack? Type2550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailPackImpact? Type2551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailPackSnapshot? Type2552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SaveGuardrailPackDTO? Type2553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailPackConflictResponseDTO? Type2554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailPackConflictResponseDTOError? Type2555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GuardrailPacksPage? Type2556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.GuardrailPack>? Type2557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaPronunciationDictItem? Type2558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CartesiaPronunciationDictionary? Type2559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CartesiaPronunciationDictItem>? Type2560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsPronunciationDictionary? Type2561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ElevenLabsPronunciationDictionaryPermissionOnResource? Type2562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResource? Type2563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceProvider? Type2564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceResourceName? Type2565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourcePaginatedResponse? Type2566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ProviderResource>? Type2567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VoiceLibraryVoiceResponse? Type2568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, double?>? Type2569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AddVoiceToProviderDTO? Type2570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CloneVoiceDTO? Type2571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type2572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiVoiceCloneDTO? Type2573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VariableValueGroupBy? Type2574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TimeRange? Type2575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TimeRangeStep? Type2576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsOperation? Type2577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsOperationOperation? Type2578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsOperationColumn? Type2579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsQuery? Type2580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsQueryTable? Type2581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AnalyticsQueryGroupByItem>? Type2582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsQueryGroupByItem? Type2583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.VariableValueGroupBy>? Type2584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AnalyticsOperation>? Type2585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsQueryDTO? Type2586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AnalyticsQuery>? Type2587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AnalyticsQueryResult? Type2588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageWorkflowNodeStarted? Type2589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageWorkflowNodeStartedType? Type2590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageAssistantStarted? Type2591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageAssistantStartedType? Type2592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageConversationUpdate? Type2593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageConversationUpdateType? Type2594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageHang? Type2595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageHangType? Type2596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageMetadata? Type2597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageMetadataType? Type2598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageModelOutput? Type2599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageModelOutputType? Type2600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSpeechUpdate? Type2601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSpeechUpdateType? Type2602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSpeechUpdateStatus? Type2603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSpeechUpdateRole? Type2604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageTranscript? Type2605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageTranscriptType? Type2606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageTranscriptRole? Type2607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageTranscriptTranscriptType? Type2608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageTranscriptConfidenceSource? Type2609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageToolCalls? Type2610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageToolCallsType? Type2611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionToolWithToolCall? Type2612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GhlToolWithToolCall? Type2613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeToolWithToolCall? Type2614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashToolWithToolCall? Type2615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerToolWithToolCall? Type2616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorToolWithToolCall? Type2617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCreateEventToolWithToolCall? Type2618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageToolCallsResult? Type2619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageToolCallsResultType? Type2620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageTransferUpdate? Type2621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageTransferUpdateType? Type2622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageUserInterrupted? Type2623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageUserInterruptedType? Type2624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageLanguageChangeDetected? Type2625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageLanguageChangeDetectedType? Type2626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageVoiceInput? Type2627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageVoiceInputType? Type2628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageAssistantSpeech? Type2629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageAssistantSpeechType? Type2630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageAssistantSpeechSource? Type2631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Timing? Type2632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageAssistantSpeechTimingDiscriminator? Type2633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageAssistantSpeechTimingDiscriminatorType? Type2634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageChatCreated? Type2635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageChatCreatedType? Type2636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageChatDeleted? Type2637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageChatDeletedType? Type2638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSessionCreated? Type2639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSessionCreatedType? Type2640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSessionUpdated? Type2641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSessionUpdatedType? Type2642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSessionDeleted? Type2643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageSessionDeletedType? Type2644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageCallDeleted? Type2645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageCallDeletedType? Type2646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageCallDeleteFailed? Type2647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageCallDeleteFailedType? Type2648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageGuardrailEvent? Type2649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessageGuardrailEventType? Type2650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientMessage? Type2651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageAssistantRequest? Type2652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageAssistantRequestType? Type2653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageConversationUpdate? Type2654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageConversationUpdateType? Type2655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageEndOfCallReport? Type2656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageEndOfCallReportType? Type2657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageEndOfCallReportEndedReason? Type2658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageHandoffDestinationRequest? Type2659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageHandoffDestinationRequestType? Type2660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageHang? Type2661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageHangType? Type2662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageKnowledgeBaseRequest? Type2663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageKnowledgeBaseRequestType? Type2664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageModelOutput? Type2665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageModelOutputType? Type2666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessagePhoneCallControl? Type2667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessagePhoneCallControlType? Type2668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessagePhoneCallControlRequest? Type2669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSpeechUpdate? Type2670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSpeechUpdateType? Type2671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSpeechUpdateStatus? Type2672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSpeechUpdateRole? Type2673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageStatusUpdate? Type2674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageStatusUpdateType? Type2675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageStatusUpdateStatus? Type2676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageStatusUpdateEndedReason? Type2677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageToolCalls? Type2678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageToolCallsType? Type2679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTransferDestinationRequest? Type2680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTransferDestinationRequestType? Type2681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTransferUpdate? Type2682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTransferUpdateType? Type2683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTranscript? Type2684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTranscriptType? Type2685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTranscriptRole? Type2686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTranscriptTranscriptType? Type2687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageTranscriptConfidenceSource? Type2688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageUserInterrupted? Type2689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageUserInterruptedType? Type2690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageLanguageChangeDetected? Type2691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageLanguageChangeDetectedType? Type2692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageVoiceInput? Type2693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageVoiceInputType? Type2694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageAssistantSpeech? Type2695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageAssistantSpeechType? Type2696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageAssistantSpeechSource? Type2697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.Timing2? Type2698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageAssistantSpeechTimingDiscriminator? Type2699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageAssistantSpeechTimingDiscriminatorType? Type2700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageVoiceRequest? Type2701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageVoiceRequestType? Type2702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallEndpointingRequest? Type2703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallEndpointingRequestType? Type2704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageChatCreated? Type2705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageChatCreatedType? Type2706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageChatDeleted? Type2707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageChatDeletedType? Type2708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSessionCreated? Type2709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSessionCreatedType? Type2710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSessionUpdated? Type2711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSessionUpdatedType? Type2712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSessionDeleted? Type2713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageSessionDeletedType? Type2714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallDeleted? Type2715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallDeletedType? Type2716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallDeleteFailed? Type2717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallDeleteFailedType? Type2718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallArtifactUploadItem? Type2719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CallArtifactUploadItemType? Type2720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallArtifactUpload? Type2721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCallArtifactUploadType? Type2722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CallArtifactUploadItem>? Type2723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderFailedDetails? Type2724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderFailedDetailsReason? Type2725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderFailedFallback? Type2726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderFailedFallbackSource? Type2727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageProviderFailed? Type2728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageProviderFailedType? Type2729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageProviderFailedComponent? Type2730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignContact? Type2731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCampaignPredial? Type2732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageCampaignPredialType? Type2733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessage? Type2734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseAssistantRequest? Type2735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseHandoffDestinationRequest? Type2736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseResponseDocument? Type2737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseKnowledgeBaseRequest? Type2738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.KnowledgeBaseResponseDocument>? Type2739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolCallResult? Type2740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ToolMessageComplete, global::Vapi.ToolMessageFailed>? Type2741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseToolCalls? Type2742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolCallResult>? Type2743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseTransferDestinationRequest? Type2744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseVoiceRequest? Type2745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseCallEndpointingRequest? Type2746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponseCampaignPredial? Type2747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ServerMessageResponse? Type2748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageAddMessage? Type2749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageAddMessageType? Type2750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageAppendContext? Type2751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageAppendContextType? Type2752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageAppendContextKind? Type2753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageControl? Type2754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageControlType? Type2755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageControlControl? Type2756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageSay? Type2757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageSayType? Type2758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageEndCall? Type2759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageEndCallType? Type2760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageTransfer? Type2761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageTransferType? Type2762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageSendTransportMessage? Type2763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessageSendTransportMessageType? Type2764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.VapiSipTransportMessage, global::Vapi.TwilioTransportMessage>? Type2765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSipTransportMessage? Type2766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioTransportMessage? Type2767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ClientInboundMessage? Type2768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.KnowledgeBaseCostType? Type2769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionCostType? Type2770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FunctionToolWithToolCallType? Type2771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GhlToolWithToolCallType? Type2772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.MakeToolWithToolCallType? Type2773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashToolWithToolCallType? Type2774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashToolWithToolCallSubType? Type2775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BashToolWithToolCallName? Type2776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerToolWithToolCallType? Type2777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerToolWithToolCallSubType? Type2778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ComputerToolWithToolCallName? Type2779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorToolWithToolCallType? Type2780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorToolWithToolCallSubType? Type2781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TextEditorToolWithToolCallName? Type2782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleCalendarCreateEventToolWithToolCallType? Type2783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsRowAppendToolWithToolCall? Type2784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoogleSheetsRowAppendToolWithToolCallType? Type2785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarAvailabilityToolWithToolCall? Type2786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarAvailabilityToolWithToolCallType? Type2787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarEventCreateToolWithToolCall? Type2788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelCalendarEventCreateToolWithToolCallType? Type2789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactCreateToolWithToolCall? Type2790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactCreateToolWithToolCallType? Type2791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactGetToolWithToolCall? Type2792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.GoHighLevelContactGetToolWithToolCallType? Type2793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSipTransportMessageTransport? Type2794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.VapiSipTransportMessageSipVerb? Type2795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TwilioTransportMessageTransport? Type2796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerCreateRequest? Type2797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerCreateRequestDiscriminator? Type2798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerCreateRequestDiscriminatorProvider? Type2799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerUpdateRequest? Type2800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerUpdateRequestDiscriminator? Type2801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerUpdateRequestDiscriminatorProvider? Type2802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerCreateRequest? Type2803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerCreateRequestDiscriminator? Type2804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerCreateRequestDiscriminatorType? Type2805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerUpdateRequest? Type2806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerUpdateRequestDiscriminator? Type2807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerUpdateRequestDiscriminatorType? Type2808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerCreateRequest? Type2809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerCreateRequestDiscriminator? Type2810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerCreateRequestDiscriminatorType? Type2811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerUpdateRequest? Type2812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerUpdateRequestDiscriminator? Type2813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerUpdateRequestDiscriminatorType? Type2814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerPreviewRequest? Type2815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerPreviewRequestDiscriminator? Type2816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerPreviewRequestDiscriminatorType? Type2817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatControllerListChatsSortOrder? Type2818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ChatControllerListChatsSortBy? Type2819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerFindAllStatus? Type2820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerFindAllSortOrder? Type2821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerFindAllSortBy? Type2822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerFindAllV2Status? Type2823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerFindAllV2SortOrder? Type2824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerFindAllV2SortBy? Type2825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.CampaignControllerGetCampaignV2ContactsStatu>? Type2826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerGetCampaignV2ContactsStatu? Type2827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.CampaignControllerGetCampaignV2ContactsSortBy? Type2828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionControllerFindAllPaginatedSortOrder? Type2829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SessionControllerFindAllPaginatedSortBy? Type2830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationControllerFindAllPaginatedSortOrder? Type2831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationControllerMetricsGetBucket? Type2832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindAllPaginatedSortOrder? Type2833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindAllPaginatedSortBy? Type2834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.FileControllerFindAllPurpose? Type2835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputControllerFindAllSortOrder? Type2836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.StructuredOutputControllerFindAllSortBy? Type2837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PersonalityControllerFindAllSortOrder? Type2838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PersonalityControllerFindAllSortBy? Type2839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScenarioControllerFindAllSortOrder? Type2840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScenarioControllerFindAllSortBy? Type2841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindAllStatus? Type2842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindAllFilterStatus? Type2843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindAllTargetType? Type2844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindAllSortOrder? Type2845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindAllSortBy? Type2846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindItemsStatus? Type2847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindItemsSortOrder? Type2848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationRunControllerFindItemsSortBy? Type2849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationSuiteControllerFindAllSortOrder? Type2850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationSuiteControllerFindAllSortBy? Type2851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationControllerFindAllSortOrder? Type2852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationControllerFindAllSortBy? Type2853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerFindAllSortOrder? Type2854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerFindAllSortBy? Type2855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardControllerFindAllSortOrder? Type2856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.BoardControllerFindAllSortBy? Type2857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalControllerGetPaginatedSortOrder? Type2858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalControllerGetPaginatedSortBy? Type2859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalControllerGetRunsPaginatedSortBy? Type2860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.EvalControllerGetRunsPaginatedSortOrder? Type2861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScorecardControllerGetPaginatedSortOrder? Type2862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ScorecardControllerGetPaginatedSortBy? Type2863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerCreateProviderResourceProvider? Type2864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerCreateProviderResourceResourceName? Type2865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerGetProviderResourcesPaginatedProvider? Type2866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerGetProviderResourcesPaginatedResourceName? Type2867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerGetProviderResourcesPaginatedSortOrder? Type2868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerGetProviderResourcesPaginatedSortBy? Type2869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerGetProviderResourceProvider? Type2870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerGetProviderResourceResourceName? Type2871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerDeleteProviderResourceProvider? Type2872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerDeleteProviderResourceResourceName? Type2873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerUpdateProviderResourceProvider? Type2874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ProviderResourceControllerUpdateProviderResourceResourceName? Type2875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantControllerRemoveResponse? Type2876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantControllerRemoveResponseDiscriminator? Type2877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AssistantControllerRemoveResponseDiscriminatorError? Type2878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Squad>? Type2879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.Call, global::Vapi.CallBatchResponse>? Type2880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.Chat, global::Vapi.CreateChatStreamResponse>? Type2881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.ResponseObject, global::Vapi.ResponseTextDeltaEvent, global::Vapi.ResponseTextDoneEvent, global::Vapi.ResponseCompletedEvent, global::Vapi.ResponseErrorEvent>? Type2882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationControllerCreateResponse? Type2883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationControllerCreateResponseDiscriminator? Type2884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.TrafficAllocationControllerCreateResponseDiscriminatorError? Type2885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerCreateResponse? Type2886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerCreateResponseDiscriminator? Type2887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerCreateResponseDiscriminatorProvider? Type2888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.PhoneNumberControllerFindAllResponseItem>? Type2889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindAllResponseItem? Type2890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindAllResponseItemDiscriminator? Type2891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindAllResponseItemDiscriminatorProvider? Type2892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindOneResponse? Type2893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindOneResponseDiscriminator? Type2894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerFindOneResponseDiscriminatorProvider? Type2895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerUpdateResponse? Type2896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerUpdateResponseDiscriminator? Type2897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerUpdateResponseDiscriminatorProvider? Type2898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerRemoveResponse? Type2899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerRemoveResponseDiscriminator? Type2900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.PhoneNumberControllerRemoveResponseDiscriminatorProvider? Type2901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerCreateResponse? Type2902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerCreateResponseDiscriminator? Type2903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerCreateResponseDiscriminatorType? Type2904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.ToolControllerFindAllResponseItem>? Type2905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerFindAllResponseItem? Type2906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerFindAllResponseItemDiscriminator? Type2907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerFindAllResponseItemDiscriminatorType? Type2908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerFindOneResponse? Type2909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerFindOneResponseDiscriminator? Type2910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerFindOneResponseDiscriminatorType? Type2911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerUpdateResponse? Type2912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerUpdateResponseDiscriminator? Type2913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerUpdateResponseDiscriminatorType? Type2914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerRemoveResponse? Type2915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerRemoveResponseDiscriminator? Type2916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerRemoveResponseDiscriminatorType? Type2917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerRemoveResponse2? Type2918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerRemoveResponseDiscriminator2? Type2919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.ToolControllerRemoveResponseDiscriminatorError? Type2920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.KnowledgeBaseV2>? Type2921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.AllOf<global::Vapi.StructuredOutputRunPreviewResponse, object>?, global::Vapi.StructuredOutputRerunResponse>? Type2922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.AllOf<global::Vapi.StructuredOutputRunPreviewResponse, object>? Type2923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Personality>? Type2924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Scenario>? Type2925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::System.Collections.Generic.IList<global::Vapi.SimulationRun>, global::Vapi.SimulationRunsPaginatedResponse>? Type2926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.SimulationRun>? Type2927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::System.Collections.Generic.IList<global::Vapi.SimulationRunItem>, global::Vapi.SimulationRunItemsPaginatedResponse>? Type2928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::System.Collections.Generic.IList<global::Vapi.SimulationSuite>, global::Vapi.SimulationSuitesPaginatedResponse>? Type2929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SimulationOnboardingErrorDTO, global::Vapi.SimulationOnboardingControllerRequirementsDraftResponse2>? Type2930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingControllerRequirementsDraftResponse2? Type2931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SimulationOnboardingErrorDTO, global::Vapi.SimulationOnboardingControllerSuiteCreateResponse2>? Type2932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingControllerSuiteCreateResponse2? Type2933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::Vapi.SimulationOnboardingErrorDTO, global::Vapi.SimulationOnboardingControllerSuiteUpdateResponse2>? Type2934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.SimulationOnboardingControllerSuiteUpdateResponse2? Type2935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.Simulation>? Type2936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerCreateResponse? Type2937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerCreateResponseDiscriminator? Type2938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerCreateResponseDiscriminatorType? Type2939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerUpdateResponse? Type2940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerUpdateResponseDiscriminator? Type2941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerUpdateResponseDiscriminatorType? Type2942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerFindOneResponse? Type2943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerFindOneResponseDiscriminator? Type2944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerFindOneResponseDiscriminatorType? Type2945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerRemoveResponse? Type2946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerRemoveResponseDiscriminator? Type2947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.InsightControllerRemoveResponseDiscriminatorType? Type2948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Vapi.AnalyticsQueryResult>? Type2949 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.VersionPinReference>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssemblyAITranscriberLanguageCode>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.DeepgramTranscriberRedactionItem>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ElevenLabsTranscriberLanguage2>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<string, global::Vapi.GladiaVocabularyItemDTO>>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GladiaTranscriberLanguage>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SonioxTranscriberLanguage>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SonioxContextGeneralItem>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SpeechmaticsCustomVocabularyItem>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.VapiTranscriberLanguage>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.FallbackAssemblyAITranscriberLanguageCode>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.FallbackDeepgramTranscriberRedactionItem>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.FallbackElevenLabsTranscriberLanguage2>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.FallbackGladiaTranscriberLanguage>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.FallbackSonioxTranscriberLanguage>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TextContent>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Condition>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.RegexCondition, global::Vapi.LiquidCondition, global::Vapi.GroupCondition>>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.ToolMessageStart, global::Vapi.ToolMessageComplete, global::Vapi.ToolMessageFailed, global::Vapi.ToolMessageDelayed>>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.VariableExtractionAlias>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolParameter>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.RegexOption>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.AssistantCustomEndpointingRule, global::Vapi.CustomerCustomEndpointingRule, global::Vapi.BothCustomEndpointingRule>>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.TransferDestinationAssistant, global::Vapi.TransferDestinationNumber, global::Vapi.TransferDestinationSip>>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SecurityFilterBase>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.StructuredDataMultiPlan>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.MinMessagesCondition, global::Vapi.MinCallDurationCondition, global::Vapi.EndedReasonCondition>>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.NumberComparatorScorecardMetricCondition, global::Vapi.BooleanComparatorScorecardMetricCondition>>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ScorecardMetric>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateStructuredOutputDTO>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateScorecardDTO>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TransientAssistantDTOClientMessage>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TransientAssistantDTOServerMessage>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TransportConfigurationTwilio>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem10>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantOverridesClientMessage>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantOverridesServerMessage>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem5>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.TransferDestinationAssistant, global::Vapi.HandoffDestinationAssistant>>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SquadMemberDTO>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.HandoffDestinationAssistant, global::Vapi.HandoffDestinationDynamic, global::Vapi.HandoffDestinationSquad>>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.KnowledgeBase>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.McpToolMessages>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OpenAIMessage>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolRef>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AnthropicBedrockModelFallbackModel>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OpenAISpeakerPersonalityPack>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Guid>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OpenAIReasonerSkill>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OpenAIModelFallbackModel>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TwilioVoicemailDetectionPlanVoicemailDetectionType>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, global::System.Collections.Generic.List<string>>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<string, global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.SystemMessage, global::Vapi.UserMessage, global::Vapi.AssistantMessage, global::Vapi.ToolMessage, global::Vapi.DeveloperMessage>>>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.SystemMessage, global::Vapi.UserMessage, global::Vapi.AssistantMessage, global::Vapi.ToolMessage, global::Vapi.DeveloperMessage>>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.ToolCallHookAction, global::Vapi.MessageAddHookAction>>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHookFilter>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.SayHookAction, global::Vapi.ToolCallHookAction, global::Vapi.MessageAddHookAction>>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.ConversationNode, global::Vapi.ToolNode>>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem8>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Edge>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.ExactReplacement, global::Vapi.RegexReplacement>>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.FormatPlanFormattersEnabledItem>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ChunkPlanPunctuationBoundarie>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ElevenLabsPronunciationDictionaryLocator>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.VapiPronunciationDictionaryLocator>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateAzureOpenAICredentialDTOModel>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AzureOpenAIDeployment>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SipTrunkGateway>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolCallHookAction>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateAssistantDTOClientMessage>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateAssistantDTOServerMessage>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem6>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantSaveResponseClientMessage>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantSaveResponseServerMessage>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem9>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ModelDeprecationNotice>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantFallbackWarning>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantClientMessage>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantServerMessage>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem14>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Assistant>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantDraftClientMessage>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantDraftServerMessage>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantDraft>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.LegacyAssistantVersion>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantVersionClientMessage>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantVersionServerMessage>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem2>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantVersion>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateAssistantDraftDTOClientMessage>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateAssistantDraftDTOServerMessage>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem11>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.UpdateAssistantDraftDTOClientMessage>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.UpdateAssistantDraftDTOServerMessage>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem12>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.UpdateAssistantDTOClientMessage>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.UpdateAssistantDTOServerMessage>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem7>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SquadVersion>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem13>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem3>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CredentialsItem4>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TranscriptWordConfidence>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolCallResultMessageWarning>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ModelCostServiceTierBreakdown>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.StructuredOutputCostBreakdown>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.PhoneNumberHookCallRinging, global::Vapi.PhoneNumberHookCallEnding>>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.MonitorResult>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.UserMessage, global::Vapi.SystemMessage, global::Vapi.BotMessage, global::Vapi.ToolCallMessage, global::Vapi.ToolCallResultMessage>>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GptLiveReasonerStepLatency>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GptLiveToolLatency>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GptLiveHandoffLatency>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TurnLatencyUnmeasuredItem>? ListType115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TurnLatency>? ListType116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TransferArtifact>? ListType117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.NodeArtifact>? ListType118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantActivation>? ListType119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Call>? ListType120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallBatchError>? ListType121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AssistantSpeechWordTimestamp>? ListType123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.PhoneNumberCallRingingHookFilter>? ListType124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.TransferPhoneNumberHookAction, global::Vapi.SayPhoneNumberHookAction>>? ListType125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.PhoneNumberCallEndingHookFilterOneOfItem>? ListType126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.PhoneNumberCallEndingHookFilter>? ListType127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateCustomerDTO>? ListType128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardAssistantOverviewDTO>? ListType129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardGoalOptionDTO>? ListType130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardAssistantGoalsDTO>? ListType131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardGoalDailyDTO>? ListType132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardGoalVersionSummaryDTO>? ListType133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardGoalCallIssueDTO>? ListType134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardGoalCallDTO>? ListType135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolCall>? ListType136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.ModelCost, global::Vapi.ChatCost>>? ListType137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Chat>? ListType138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ResponseOutputText>? ListType139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ResponseOutputMessage>? ListType140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.DialPlanEntry>? ListType141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateCampaignDTOServerMessage>? ListType142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CampaignServerMessage>? ListType143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Campaign>? ListType144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CampaignSummaryServerMessage>? ListType145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CampaignSummary>? ListType146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CampaignContactWithOutcome>? ListType147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.RelayCommandSay, global::Vapi.RelayCommandNote>>? ListType148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.ModelCost, global::Vapi.AnalysisCost, global::Vapi.SessionCost>>? ListType149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Session>? ListType150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TrafficAllocationTarget>? ListType151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CreateTrafficAllocationTargetDTO>? ListType152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TrafficAllocation>? ListType153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TrafficTabStructuredOutputValueCountDTO>? ListType154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TrafficTabEndedReasonCountDTO>? ListType155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TrafficTabTimeseriesPointDTO>? ListType156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TrafficTabStructuredOutputDTO>? ListType157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TrafficTabVersionMetricsDTO>? ListType158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.ByoPhoneNumber, global::Vapi.TwilioPhoneNumber, global::Vapi.VonagePhoneNumber, global::Vapi.VapiPhoneNumber, global::Vapi.TelnyxPhoneNumber>>? ListType159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CodeToolEnvironmentVariable>? ListType160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolVersion>? ListType161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolDraft>? ListType162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Skill>? ListType163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SkillUsageAssistantDTO>? ListType164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SkillVersion>? ListType165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.File>? ListType166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.KnowledgeBaseV2File>? ListType167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardIssueDailyDTO>? ListType168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardIssueVersionDTO>? ListType169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardFacetsDTOStatuse>? ListType170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardIssueSummaryDTO>? ListType171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.StructuredOutput>? ListType172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TestSuite>? ListType173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TestSuiteTestScorerAI>? ListType174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.TestSuiteTestVoice, global::Vapi.TestSuiteTestChat>>? ListType175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TestSuiteRunScorerAI>? ListType176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TestSuiteRunTestAttempt>? ListType177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TestSuiteRunTestResult>? ListType178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TestSuiteRun>? ListType179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationHookWebhookAction>? ListType180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TranscriptKeyValue>? ListType181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.EvaluationPlanItem>? ListType182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.SimulationHookCallStarted, global::Vapi.SimulationHookCallEnded>>? ListType183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ScenarioToolMock>? ListType184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.LatencyExpectation>? ListType185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.SimulationRunSimulationEntry, global::Vapi.SimulationRunSuiteEntry>>? ListType186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationRunListItem>? ListType187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TranscriptKeyValueResult>? ListType188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.TranscriptMetricEvaluationResult>? ListType189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.StructuredOutputEvaluationResult>? ListType190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.LatencyEvaluationResult>? ListType191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationRunItemImprovementSuggestion>? ListType192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationRunItem>? ListType193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationSuiteTargetAssignment>? ListType194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationSuite>? ListType195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GeneratedScenario>? ListType196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationOnboardingRequirementDTO>? ListType197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationOnboardingOpenQuestionDTO>? ListType198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationOnboardingCoverageGapDTO>? ListType199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationOnboardingSuiteSimulationDTO>? ListType200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationOnboardingToolGapDTO>? ListType201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationOnboardingSuiteEditDTO>? ListType202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.InsightFormula>? ListType203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.EventsTableStringCondition, global::Vapi.EventsTableNumberCondition, global::Vapi.EventsTableBooleanCondition>>? ListType204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Insight>? ListType205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.OneOf<global::Vapi.BoardInsightItem, global::Vapi.BoardMetricWidgetItem>>? ListType206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Board>? ListType207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ChatEvalAssistantMessageMockToolCall>? ListType208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Eval>? ListType209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.EvalRunResult>? ListType210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.EvalRun>? ListType211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Scorecard>? ListType212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GoalEvaluationCurrentCallRequestDTO>? ListType213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GoalEvaluationCurrentCallResponseDTO>? ListType214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardAffectedCallDTO>? ListType215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardCallIssueDTO>? ListType216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallHealthDashboardIssueActivityDTO>? ListType217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.PendingInvitationDTO>? ListType218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AzureOpenAICredentialModel>? ListType219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.UpdateAzureOpenAICredentialDTOModel>? ListType220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolTemplateSetup>? ListType221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SyncVoiceLibraryDTOProvider>? ListType222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GuardrailRuleUsage>? ListType223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GuardrailRule>? ListType224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.GuardrailPack>? ListType225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CartesiaPronunciationDictItem>? ListType226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ProviderResource>? ListType227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AnalyticsQueryGroupByItem>? ListType229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.VariableValueGroupBy>? ListType230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AnalyticsOperation>? ListType231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AnalyticsQuery>? ListType232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CallArtifactUploadItem>? ListType233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.KnowledgeBaseResponseDocument>? ListType234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolCallResult>? ListType235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.CampaignControllerGetCampaignV2ContactsStatu>? ListType236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Squad>? ListType237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.PhoneNumberControllerFindAllResponseItem>? ListType238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.ToolControllerFindAllResponseItem>? ListType239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.KnowledgeBaseV2>? ListType240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Personality>? ListType241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Scenario>? ListType242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::System.Collections.Generic.List<global::Vapi.SimulationRun>, global::Vapi.SimulationRunsPaginatedResponse>? ListType243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.SimulationRun>? ListType244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::System.Collections.Generic.List<global::Vapi.SimulationRunItem>, global::Vapi.SimulationRunItemsPaginatedResponse>? ListType245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Vapi.OneOf<global::System.Collections.Generic.List<global::Vapi.SimulationSuite>, global::Vapi.SimulationSuitesPaginatedResponse>? ListType246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.Simulation>? ListType247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Vapi.AnalyticsQueryResult>? ListType248 { get; set; }
    }
}