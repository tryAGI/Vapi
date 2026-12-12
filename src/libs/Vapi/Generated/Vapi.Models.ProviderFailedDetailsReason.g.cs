
#nullable enable

namespace Vapi
{
    /// <summary>
    /// The existing call ended reason code for this provider failure.
    /// </summary>
    public enum ProviderFailedDetailsReason
    {
        /// <summary>
        ///
        /// </summary>
        AssistantEndedCall,
        /// <summary>
        ///
        /// </summary>
        AssistantEndedCallAfterMessageSpoken,
        /// <summary>
        ///
        /// </summary>
        AssistantEndedCallWithHangupTask,
        /// <summary>
        ///
        /// </summary>
        AssistantForwardedCall,
        /// <summary>
        ///
        /// </summary>
        AssistantJoinTimedOut,
        /// <summary>
        ///
        /// </summary>
        AssistantNotFound,
        /// <summary>
        ///
        /// </summary>
        AssistantNotValid,
        /// <summary>
        ///
        /// </summary>
        AssistantRequestFailed,
        /// <summary>
        ///
        /// </summary>
        AssistantRequestReturnedError,
        /// <summary>
        ///
        /// </summary>
        AssistantRequestReturnedForwardingPhoneNumber,
        /// <summary>
        ///
        /// </summary>
        AssistantRequestReturnedInvalidAssistant,
        /// <summary>
        ///
        /// </summary>
        AssistantRequestReturnedNoAssistant,
        /// <summary>
        ///
        /// </summary>
        AssistantRequestReturnedUnspeakableError,
        /// <summary>
        ///
        /// </summary>
        AssistantSaidEndCallPhrase,
        /// <summary>
        ///
        /// </summary>
        CallDeleted,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorNeitherAssistantNorServerSet,
        /// <summary>
        ///
        /// </summary>
        CallEndingHookExecutedSay,
        /// <summary>
        ///
        /// </summary>
        CallEndingHookExecutedTransfer,
        /// <summary>
        ///
        /// </summary>
        CallForwardingNoAnswer,
        /// <summary>
        ///
        /// </summary>
        CallForwardingOperatorBusy,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorAssistantDidNotReceiveCustomerAudio,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorConfigfaultModelUnsupportedInSquad,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorConfigfaultTransportUnsupportedForModel,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorPipelineNoAvailableLlmModel,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorPipelineWsModelConnectionFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropic500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropicBedrock500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropicLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropicVertex500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnthropicVertexLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnyscale500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAnyscaleLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAzureOpenai500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultAzureOpenaiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultBaseten500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultBaseten503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultBasetenLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCartesia500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCartesia502ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCartesia503ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCartesia522ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCerebras500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCerebras503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCerebrasLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCustomLlm500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultCustomLlmLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepSeek500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepSeekLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepgramReturning502NetworkError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepinfra500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultDeepinfraLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultElevenLabs500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultElevenLabs503ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultGoogle500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultGoogle503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultGoogleLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultGroq500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultGroq503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultGroqLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultInflectionAi500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultInflectionAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultMinimax500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultMinimax503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultMinimaxLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultMistral500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultMistral503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultMistralLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOpenai500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOpenai503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOpenaiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOpenrouter500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOpenrouterLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOutboundSip403Forbidden,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOutboundSip408RequestTimeout,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultPerplexityAi500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultPerplexityAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultPhonicRealtimeFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultPlayht502GatewayError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultPlayht504GatewayError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultRimeAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultRunpod500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultRunpod503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultRunpodLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultTogetherAi500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultTogetherAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultTransportNeverConnected,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultVapi500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultVapi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultVapiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultVapiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultVapiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultXai500ServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultXai503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorProviderfaultXaiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorSipInboundCallFailedToConnect,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorSipOutboundCallFailedToConnect,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorTransferFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropic401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropic403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropic429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicVertex401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnyscale401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnyscale403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAnyscale429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssemblyAiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssemblyAiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAssistantHandoffStartFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAzureOpenai401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAzureOpenai429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAzureSpeechTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultAzureVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultBaseten401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultBaseten403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultBaseten429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCallStartFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCartesiaRequestedPayment,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCartesiaSocketHangUp,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCartesiaTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCartesiaVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCerebras401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCerebras403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCerebras429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultChatPipelineFailedToStart,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCustomLlm401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCustomLlm429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultCustomTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepSeek401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepSeek429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepgramReturning404NotFound,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepgramTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepgramVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepinfra401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultDeepinfra429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsInvalidApiKey,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsQuotaExceeded,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsUnsupportedModel,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultElevenLabsVoiceNotFound,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGladiaTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGoogle401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGoogle403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGoogle429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGoogleTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGroq400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGroq401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGroq403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGroq429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGuardrailEvaluationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultGuardrailPlaybackTimeout,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultHumeVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultInflectionAi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultInflectionAi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultInworldVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultLmntVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMicrosoftVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMinimax401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMinimax403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMinimax429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMinimaxVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMistral400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMistral401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMistral403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultMistral429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultNeuphonicVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenai401AccountNotInOrganization,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenai401IncorrectApiKey,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenai401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenai403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenai429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenai429RateLimitReached,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenaiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenaiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenrouter401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultOpenrouter429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPerplexityAi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPerplexityAi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPhonicNotAvailable,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayht401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayht429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayhtInvalidEmotion,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayhtInvalidVoice,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayhtOutOfCredits,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayhtRequestTimedOut,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayhtUnexpectedError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayhtVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultReson8TranscriberAuthFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultReson8TranscriberClosed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultReson8TranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultReson8TranscriberInvalidConfig,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultReson8TranscriberRateLimited,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultRimeAiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultRunpod401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultRunpod403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultRunpod429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSesameVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSmallestAiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSonioxTranscriberAuthFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSonioxTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSonioxTranscriberRateLimited,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSonioxTranscriberServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTalkscriberTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTavusVideoFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTogetherAi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTogetherAi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTransportConnectedButCallNotActive,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultTransportNeverConnected,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapiTranscriberRetiredModel,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultVapiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultWellsaidVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultWorkerDied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultWorkerNotAvailable,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXai400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXai401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXai403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXai429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXaiTranscriberAuthFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXaiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXaiTranscriberInvalidConfig,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXaiTranscriberRateLimited,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXaiTranscriberServerError,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorVapifaultXaiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorWarmTransferAssistantCancelled,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorWarmTransferMaxDuration,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorWarmTransferMicrophoneTimeout,
        /// <summary>
        ///
        /// </summary>
        CallInProgressErrorWarmTransferSilenceTimeout,
        /// <summary>
        ///
        /// </summary>
        CallInProgressGuardrailBlocked,
        /// <summary>
        ///
        /// </summary>
        CallInProgressSipCompletedCall,
        /// <summary>
        ///
        /// </summary>
        CallInProgressTwilioCompletedCall,
        /// <summary>
        ///
        /// </summary>
        CallRingingErrorSipInboundCallFailedToConnect,
        /// <summary>
        ///
        /// </summary>
        CallRingingHookExecutedSay,
        /// <summary>
        ///
        /// </summary>
        CallRingingHookExecutedTransfer,
        /// <summary>
        ///
        /// </summary>
        CallRingingSipInboundCallerHungupBeforeCallConnect,
        /// <summary>
        ///
        /// </summary>
        CallStartAssistantVersionErrorValidation,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorFraudCheckFailed,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorGetAssistant,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorGetCustomer,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorGetPhoneNumber,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorGetResourcesValidation,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorGetTransport,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorSubscriptionConcurrencyLimitReached,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorSubscriptionFrozen,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorSubscriptionInsufficientCredits,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorSubscriptionUpgradeFailed,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorSubscriptionWalletDoesNotExist,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorTwilioCredentialRejected,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorVapiNumberInternational,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorVapiNumberOutboundDailyLimit,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorVapifaultDatabaseError,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorVapifaultGetOrg,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorVapifaultGetSubscription,
        /// <summary>
        ///
        /// </summary>
        CallStartErrorVapifaultWorkerNotAvailable,
        /// <summary>
        ///
        /// </summary>
        CallStartSquadVersionErrorValidation,
        /// <summary>
        ///
        /// </summary>
        CustomerBusy,
        /// <summary>
        ///
        /// </summary>
        CustomerDidNotAnswer,
        /// <summary>
        ///
        /// </summary>
        CustomerDidNotGiveMicrophonePermission,
        /// <summary>
        ///
        /// </summary>
        CustomerEndedCall,
        /// <summary>
        ///
        /// </summary>
        CustomerEndedCallAfterWarmTransferAttempt,
        /// <summary>
        ///
        /// </summary>
        CustomerEndedCallBeforeWarmTransfer,
        /// <summary>
        ///
        /// </summary>
        CustomerEndedCallDuringTransfer,
        /// <summary>
        ///
        /// </summary>
        ExceededMaxDuration,
        /// <summary>
        ///
        /// </summary>
        ManuallyCanceled,
        /// <summary>
        ///
        /// </summary>
        PhoneCallProviderBypassEnabledButNoCallReceived,
        /// <summary>
        ///
        /// </summary>
        PhoneCallProviderClosedWebsocket,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropic400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropic401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropic403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropic429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropic500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropic503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicBedrock400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicBedrock401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicBedrock403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicBedrock429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicBedrock500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicBedrock503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicBedrockLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicVertex400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicVertex401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicVertex403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicVertex429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicVertex500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicVertex503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnthropicVertexLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnyscale400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnyscale401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnyscale403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnyscale429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnyscale500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnyscale503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAnyscaleLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAssemblyAiReturning400InsufficentFunds,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAssemblyAiReturning400PaidOnlyFeature,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAssemblyAiReturning401InvalidCredentials,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAssemblyAiReturning500InvalidSchema,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAssemblyAiReturning500WordBoostParsingFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAssemblyAiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAssemblyAiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureOpenai400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureOpenai401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureOpenai403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureOpenai429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureOpenai500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureOpenai503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureOpenaiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureSpeechTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorAzureVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorBaseten400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorBaseten401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorBaseten403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorBaseten429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorBaseten500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorBaseten503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorBasetenLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesia500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesia502ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesia503ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesia522ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesiaRequestedPayment,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesiaSocketHangUp,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesiaTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCartesiaVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCerebras400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCerebras401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCerebras403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCerebras429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCerebras500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCerebras503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCerebrasLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomLlm400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomLlm401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomLlm403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomLlm429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomLlm500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomLlm503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomLlmLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorCustomVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepSeek400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepSeek401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepSeek403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepSeek429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepSeek500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepSeek503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepSeekLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturning401InvalidCredentials,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturning403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturning404NotFound,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturning500InvalidJson,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturning502BadGatewayEhostunreach,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturning502NetworkError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramReturningEconnreset,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramTranscriberApiKeyMissing,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepgramVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepinfra400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepinfra401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepinfra403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepinfra429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepinfra500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepinfra503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorDeepinfraLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabs500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabs503ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsBlockedAccountInProbation,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsInvalidApiKey,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsInvalidVoiceSamples,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsMaxCharacterLimitExceeded,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsMissingSamplesForVoiceClone,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsQuotaExceeded,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsUnauthorizedAccess,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsUnauthorizedToAccessModel,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsUnsupportedModel,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsVapiVoiceDisabledByOwner,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsVoiceDisabledByOwner,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsVoiceNotFineTuned,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorElevenLabsVoiceNotFound,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGladiaTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogle400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogle401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogle403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogle429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogle500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogle503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogleLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGoogleTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGroq400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGroq401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGroq403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGroq429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGroq500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGroq503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorGroqLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorHumeVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInflectionAi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInflectionAi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInflectionAi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInflectionAi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInflectionAi500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInflectionAi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInflectionAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorInworldVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorLmntVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMicrosoftVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMicrosoftVoiceRequestCanceled,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimax400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimax401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimax403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimax429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimax500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimax503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimaxLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMinimaxVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMistral400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMistral401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMistral403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMistral429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMistral500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMistral503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorMistralLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorNeuphonicVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai401AccountNotInOrganization,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai401IncorrectApiKey,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai429RateLimitReached,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenai503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenaiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenaiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenaiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenrouter400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenrouter401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenrouter403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenrouter429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenrouter500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenrouter503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorOpenrouterLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPerplexityAi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPerplexityAi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPerplexityAi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPerplexityAi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPerplexityAi500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPerplexityAi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPerplexityAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayht401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayht403ForbiddenApiAccessNotAvailable,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayht403ForbiddenOutOfCharacters,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayht429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayht502GatewayError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayht504GatewayError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayhtInvalidEmotion,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayhtInvalidVoice,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayhtOutOfCredits,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayhtRequestTimedOut,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayhtUnexpectedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayhtVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorReson8TranscriberAuthFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorReson8TranscriberClosed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorReson8TranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorReson8TranscriberInvalidConfig,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorReson8TranscriberRateLimited,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRimeAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRimeAiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRunpod400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRunpod401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRunpod403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRunpod429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRunpod500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRunpod503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorRunpodLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSesameVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSmallestAiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSonioxTranscriberAuthFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSonioxTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSonioxTranscriberInvalidConfig,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSonioxTranscriberRateLimited,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSonioxTranscriberServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorSpeechmaticsTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTalkscriberTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTavusVideoFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTogetherAi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTogetherAi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTogetherAi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTogetherAi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTogetherAi500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTogetherAi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorTogetherAiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapi400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapi401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapi403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapi429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapi500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapi503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorVapiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorWellsaidVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXai400BadRequestValidationFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXai401Unauthorized,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXai403ModelAccessDenied,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXai429ExceededQuota,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXai500ServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXai503ServerOverloadedError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXaiLlmFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXaiTranscriberAuthFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXaiTranscriberFailed,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXaiTranscriberInvalidConfig,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXaiTranscriberRateLimited,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXaiTranscriberServerError,
        /// <summary>
        ///
        /// </summary>
        PipelineErrorXaiVoiceFailed,
        /// <summary>
        ///
        /// </summary>
        ScheduledCallDeleted,
        /// <summary>
        ///
        /// </summary>
        SilenceTimedOut,
        /// <summary>
        ///
        /// </summary>
        SipOutboundCarrierReleasedCall,
        /// <summary>
        ///
        /// </summary>
        SipOutboundUnallocatedNumber,
        /// <summary>
        ///
        /// </summary>
        TwilioFailedToConnectCall,
        /// <summary>
        ///
        /// </summary>
        TwilioReportedCustomerMisdialed,
        /// <summary>
        ///
        /// </summary>
        Voicemail,
        /// <summary>
        ///
        /// </summary>
        VonageCompleted,
        /// <summary>
        ///
        /// </summary>
        VonageDisconnected,
        /// <summary>
        ///
        /// </summary>
        VonageFailedToConnectCall,
        /// <summary>
        ///
        /// </summary>
        VonageRejected,
        /// <summary>
        ///
        /// </summary>
        WorkerShutdown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProviderFailedDetailsReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProviderFailedDetailsReason value)
        {
            return value switch
            {
                ProviderFailedDetailsReason.AssistantEndedCall => "assistant-ended-call",
                ProviderFailedDetailsReason.AssistantEndedCallAfterMessageSpoken => "assistant-ended-call-after-message-spoken",
                ProviderFailedDetailsReason.AssistantEndedCallWithHangupTask => "assistant-ended-call-with-hangup-task",
                ProviderFailedDetailsReason.AssistantForwardedCall => "assistant-forwarded-call",
                ProviderFailedDetailsReason.AssistantJoinTimedOut => "assistant-join-timed-out",
                ProviderFailedDetailsReason.AssistantNotFound => "assistant-not-found",
                ProviderFailedDetailsReason.AssistantNotValid => "assistant-not-valid",
                ProviderFailedDetailsReason.AssistantRequestFailed => "assistant-request-failed",
                ProviderFailedDetailsReason.AssistantRequestReturnedError => "assistant-request-returned-error",
                ProviderFailedDetailsReason.AssistantRequestReturnedForwardingPhoneNumber => "assistant-request-returned-forwarding-phone-number",
                ProviderFailedDetailsReason.AssistantRequestReturnedInvalidAssistant => "assistant-request-returned-invalid-assistant",
                ProviderFailedDetailsReason.AssistantRequestReturnedNoAssistant => "assistant-request-returned-no-assistant",
                ProviderFailedDetailsReason.AssistantRequestReturnedUnspeakableError => "assistant-request-returned-unspeakable-error",
                ProviderFailedDetailsReason.AssistantSaidEndCallPhrase => "assistant-said-end-call-phrase",
                ProviderFailedDetailsReason.CallDeleted => "call-deleted",
                ProviderFailedDetailsReason.CallStartErrorNeitherAssistantNorServerSet => "call-start-error-neither-assistant-nor-server-set",
                ProviderFailedDetailsReason.CallEndingHookExecutedSay => "call.ending.hook-executed-say",
                ProviderFailedDetailsReason.CallEndingHookExecutedTransfer => "call.ending.hook-executed-transfer",
                ProviderFailedDetailsReason.CallForwardingNoAnswer => "call.forwarding.no-answer",
                ProviderFailedDetailsReason.CallForwardingOperatorBusy => "call.forwarding.operator-busy",
                ProviderFailedDetailsReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio => "call.in-progress.error-assistant-did-not-receive-customer-audio",
                ProviderFailedDetailsReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad => "call.in-progress.error-configfault-model-unsupported-in-squad",
                ProviderFailedDetailsReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel => "call.in-progress.error-configfault-transport-unsupported-for-model",
                ProviderFailedDetailsReason.CallInProgressErrorPipelineNoAvailableLlmModel => "call.in-progress.error-pipeline-no-available-llm-model",
                ProviderFailedDetailsReason.CallInProgressErrorPipelineWsModelConnectionFailed => "call.in-progress.error-pipeline-ws-model-connection-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic500ServerError => "call.in-progress.error-providerfault-anthropic-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError => "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError => "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError => "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed => "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicLlmFailed => "call.in-progress.error-providerfault-anthropic-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError => "call.in-progress.error-providerfault-anthropic-vertex-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError => "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed => "call.in-progress.error-providerfault-anthropic-vertex-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale500ServerError => "call.in-progress.error-providerfault-anyscale-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError => "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed => "call.in-progress.error-providerfault-anyscale-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError => "call.in-progress.error-providerfault-azure-openai-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError => "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed => "call.in-progress.error-providerfault-azure-openai-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten500ServerError => "call.in-progress.error-providerfault-baseten-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError => "call.in-progress.error-providerfault-baseten-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBasetenLlmFailed => "call.in-progress.error-providerfault-baseten-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia500ServerError => "call.in-progress.error-providerfault-cartesia-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia502ServerError => "call.in-progress.error-providerfault-cartesia-502-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia503ServerError => "call.in-progress.error-providerfault-cartesia-503-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia522ServerError => "call.in-progress.error-providerfault-cartesia-522-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras500ServerError => "call.in-progress.error-providerfault-cerebras-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError => "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebrasLlmFailed => "call.in-progress.error-providerfault-cerebras-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm500ServerError => "call.in-progress.error-providerfault-custom-llm-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError => "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed => "call.in-progress.error-providerfault-custom-llm-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek500ServerError => "call.in-progress.error-providerfault-deep-seek-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError => "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed => "call.in-progress.error-providerfault-deep-seek-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson => "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach => "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError => "call.in-progress.error-providerfault-deepgram-returning-502-network-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra500ServerError => "call.in-progress.error-providerfault-deepinfra-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError => "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed => "call.in-progress.error-providerfault-deepinfra-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs500ServerError => "call.in-progress.error-providerfault-eleven-labs-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs503ServerError => "call.in-progress.error-providerfault-eleven-labs-503-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade => "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade => "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner => "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner => "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle500ServerError => "call.in-progress.error-providerfault-google-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError => "call.in-progress.error-providerfault-google-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogleLlmFailed => "call.in-progress.error-providerfault-google-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq500ServerError => "call.in-progress.error-providerfault-groq-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError => "call.in-progress.error-providerfault-groq-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroqLlmFailed => "call.in-progress.error-providerfault-groq-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi500ServerError => "call.in-progress.error-providerfault-inflection-ai-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError => "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed => "call.in-progress.error-providerfault-inflection-ai-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax500ServerError => "call.in-progress.error-providerfault-minimax-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError => "call.in-progress.error-providerfault-minimax-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimaxLlmFailed => "call.in-progress.error-providerfault-minimax-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral500ServerError => "call.in-progress.error-providerfault-mistral-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError => "call.in-progress.error-providerfault-mistral-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistralLlmFailed => "call.in-progress.error-providerfault-mistral-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai500ServerError => "call.in-progress.error-providerfault-openai-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError => "call.in-progress.error-providerfault-openai-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenaiLlmFailed => "call.in-progress.error-providerfault-openai-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter500ServerError => "call.in-progress.error-providerfault-openrouter-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError => "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed => "call.in-progress.error-providerfault-openrouter-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden => "call.in-progress.error-providerfault-outbound-sip-403-forbidden",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired => "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout => "call.in-progress.error-providerfault-outbound-sip-408-request-timeout",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable => "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable => "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError => "call.in-progress.error-providerfault-perplexity-ai-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError => "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed => "call.in-progress.error-providerfault-perplexity-ai-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed => "call.in-progress.error-providerfault-phonic-realtime-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht502GatewayError => "call.in-progress.error-providerfault-playht-502-gateway-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht504GatewayError => "call.in-progress.error-providerfault-playht-504-gateway-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRimeAiLlmFailed => "call.in-progress.error-providerfault-rime-ai-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod500ServerError => "call.in-progress.error-providerfault-runpod-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError => "call.in-progress.error-providerfault-runpod-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpodLlmFailed => "call.in-progress.error-providerfault-runpod-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi500ServerError => "call.in-progress.error-providerfault-together-ai-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError => "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed => "call.in-progress.error-providerfault-together-ai-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTransportNeverConnected => "call.in-progress.error-providerfault-transport-never-connected",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi500ServerError => "call.in-progress.error-providerfault-vapi-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError => "call.in-progress.error-providerfault-vapi-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiLlmFailed => "call.in-progress.error-providerfault-vapi-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiTranscriberFailed => "call.in-progress.error-providerfault-vapi-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiVoiceFailed => "call.in-progress.error-providerfault-vapi-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai500ServerError => "call.in-progress.error-providerfault-xai-500-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError => "call.in-progress.error-providerfault-xai-503-server-overloaded-error",
                ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXaiLlmFailed => "call.in-progress.error-providerfault-xai-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorSipInboundCallFailedToConnect => "call.in-progress.error-sip-inbound-call-failed-to-connect",
                ProviderFailedDetailsReason.CallInProgressErrorSipOutboundCallFailedToConnect => "call.in-progress.error-sip-outbound-call-failed-to-connect",
                ProviderFailedDetailsReason.CallInProgressErrorTransferFailed => "call.in-progress.error-transfer-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed => "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic401Unauthorized => "call.in-progress.error-vapifault-anthropic-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied => "call.in-progress.error-vapifault-anthropic-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota => "call.in-progress.error-vapifault-anthropic-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed => "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized => "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied => "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota => "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed => "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized => "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied => "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota => "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed => "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale401Unauthorized => "call.in-progress.error-vapifault-anyscale-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied => "call.in-progress.error-vapifault-anyscale-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota => "call.in-progress.error-vapifault-anyscale-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds => "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature => "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials => "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema => "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed => "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed => "call.in-progress.error-vapifault-assembly-ai-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed => "call.in-progress.error-vapifault-assembly-ai-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed => "call.in-progress.error-vapifault-assistant-handoff-start-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed => "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized => "call.in-progress.error-vapifault-azure-openai-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied => "call.in-progress.error-vapifault-azure-openai-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota => "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed => "call.in-progress.error-vapifault-azure-speech-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureVoiceFailed => "call.in-progress.error-vapifault-azure-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed => "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten401Unauthorized => "call.in-progress.error-vapifault-baseten-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied => "call.in-progress.error-vapifault-baseten-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten429ExceededQuota => "call.in-progress.error-vapifault-baseten-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartFailed => "call.in-progress.error-vapifault-call-start-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing => "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaRequestedPayment => "call.in-progress.error-vapifault-cartesia-requested-payment",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaSocketHangUp => "call.in-progress.error-vapifault-cartesia-socket-hang-up",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed => "call.in-progress.error-vapifault-cartesia-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaVoiceFailed => "call.in-progress.error-vapifault-cartesia-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed => "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras401Unauthorized => "call.in-progress.error-vapifault-cerebras-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied => "call.in-progress.error-vapifault-cerebras-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras429ExceededQuota => "call.in-progress.error-vapifault-cerebras-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultChatPipelineFailedToStart => "call.in-progress.error-vapifault-chat-pipeline-failed-to-start",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed => "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized => "call.in-progress.error-vapifault-custom-llm-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied => "call.in-progress.error-vapifault-custom-llm-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota => "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomTranscriberFailed => "call.in-progress.error-vapifault-custom-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed => "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized => "call.in-progress.error-vapifault-deep-seek-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied => "call.in-progress.error-vapifault-deep-seek-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota => "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination => "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials => "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied => "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound => "call.in-progress.error-vapifault-deepgram-returning-404-not-found",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed => "call.in-progress.error-vapifault-deepgram-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramVoiceFailed => "call.in-progress.error-vapifault-deepgram-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed => "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized => "call.in-progress.error-vapifault-deepinfra-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied => "call.in-progress.error-vapifault-deepinfra-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota => "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation => "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade => "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy => "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade => "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade => "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification => "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey => "call.in-progress.error-vapifault-eleven-labs-invalid-api-key",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples => "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded => "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone => "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus => "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded => "call.in-progress.error-vapifault-eleven-labs-quota-exceeded",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade => "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed => "call.in-progress.error-vapifault-eleven-labs-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess => "call.in-progress.error-vapifault-eleven-labs-unauthorized-access",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel => "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel => "call.in-progress.error-vapifault-eleven-labs-unsupported-model",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner => "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed => "call.in-progress.error-vapifault-eleven-labs-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers => "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned => "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed => "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound => "call.in-progress.error-vapifault-eleven-labs-voice-not-found",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGladiaTranscriberFailed => "call.in-progress.error-vapifault-gladia-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed => "call.in-progress.error-vapifault-google-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle401Unauthorized => "call.in-progress.error-vapifault-google-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied => "call.in-progress.error-vapifault-google-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle429ExceededQuota => "call.in-progress.error-vapifault-google-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogleTranscriberFailed => "call.in-progress.error-vapifault-google-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed => "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq401Unauthorized => "call.in-progress.error-vapifault-groq-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied => "call.in-progress.error-vapifault-groq-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq429ExceededQuota => "call.in-progress.error-vapifault-groq-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed => "call.in-progress.error-vapifault-guardrail-evaluation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout => "call.in-progress.error-vapifault-guardrail-playback-timeout",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultHumeVoiceFailed => "call.in-progress.error-vapifault-hume-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed => "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized => "call.in-progress.error-vapifault-inflection-ai-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied => "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota => "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultInworldVoiceFailed => "call.in-progress.error-vapifault-inworld-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultLmntVoiceFailed => "call.in-progress.error-vapifault-lmnt-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed => "call.in-progress.error-vapifault-microsoft-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed => "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax401Unauthorized => "call.in-progress.error-vapifault-minimax-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied => "call.in-progress.error-vapifault-minimax-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax429ExceededQuota => "call.in-progress.error-vapifault-minimax-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimaxVoiceFailed => "call.in-progress.error-vapifault-minimax-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed => "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral401Unauthorized => "call.in-progress.error-vapifault-mistral-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied => "call.in-progress.error-vapifault-mistral-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral429ExceededQuota => "call.in-progress.error-vapifault-mistral-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed => "call.in-progress.error-vapifault-neuphonic-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed => "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization => "call.in-progress.error-vapifault-openai-401-account-not-in-organization",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey => "call.in-progress.error-vapifault-openai-401-incorrect-api-key",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401Unauthorized => "call.in-progress.error-vapifault-openai-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied => "call.in-progress.error-vapifault-openai-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429ExceededQuota => "call.in-progress.error-vapifault-openai-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429RateLimitReached => "call.in-progress.error-vapifault-openai-429-rate-limit-reached",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed => "call.in-progress.error-vapifault-openai-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiVoiceFailed => "call.in-progress.error-vapifault-openai-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed => "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized => "call.in-progress.error-vapifault-openrouter-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied => "call.in-progress.error-vapifault-openrouter-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota => "call.in-progress.error-vapifault-openrouter-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed => "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized => "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied => "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota => "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPhonicNotAvailable => "call.in-progress.error-vapifault-phonic-not-available",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht401Unauthorized => "call.in-progress.error-vapifault-playht-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable => "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters => "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht429ExceededQuota => "call.in-progress.error-vapifault-playht-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion => "call.in-progress.error-vapifault-playht-invalid-emotion",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidVoice => "call.in-progress.error-vapifault-playht-invalid-voice",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtOutOfCredits => "call.in-progress.error-vapifault-playht-out-of-credits",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut => "call.in-progress.error-vapifault-playht-request-timed-out",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtUnexpectedError => "call.in-progress.error-vapifault-playht-unexpected-error",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceFailed => "call.in-progress.error-vapifault-playht-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri => "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed => "call.in-progress.error-vapifault-reson8-transcriber-auth-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberClosed => "call.in-progress.error-vapifault-reson8-transcriber-closed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberFailed => "call.in-progress.error-vapifault-reson8-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig => "call.in-progress.error-vapifault-reson8-transcriber-invalid-config",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited => "call.in-progress.error-vapifault-reson8-transcriber-rate-limited",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultRimeAiVoiceFailed => "call.in-progress.error-vapifault-rime-ai-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed => "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod401Unauthorized => "call.in-progress.error-vapifault-runpod-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied => "call.in-progress.error-vapifault-runpod-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod429ExceededQuota => "call.in-progress.error-vapifault-runpod-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSesameVoiceFailed => "call.in-progress.error-vapifault-sesame-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed => "call.in-progress.error-vapifault-smallest-ai-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed => "call.in-progress.error-vapifault-soniox-transcriber-auth-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberFailed => "call.in-progress.error-vapifault-soniox-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig => "call.in-progress.error-vapifault-soniox-transcriber-invalid-config",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited => "call.in-progress.error-vapifault-soniox-transcriber-rate-limited",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberServerError => "call.in-progress.error-vapifault-soniox-transcriber-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed => "call.in-progress.error-vapifault-speechmatics-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed => "call.in-progress.error-vapifault-talkscriber-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTavusVideoFailed => "call.in-progress.error-vapifault-tavus-video-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed => "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized => "call.in-progress.error-vapifault-together-ai-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied => "call.in-progress.error-vapifault-together-ai-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota => "call.in-progress.error-vapifault-together-ai-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive => "call.in-progress.error-vapifault-transport-connected-but-call-not-active",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportNeverConnected => "call.in-progress.error-vapifault-transport-never-connected",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed => "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi401Unauthorized => "call.in-progress.error-vapifault-vapi-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied => "call.in-progress.error-vapifault-vapi-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi429ExceededQuota => "call.in-progress.error-vapifault-vapi-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiLlmFailed => "call.in-progress.error-vapifault-vapi-llm-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberFailed => "call.in-progress.error-vapifault-vapi-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel => "call.in-progress.error-vapifault-vapi-transcriber-retired-model",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiVoiceFailed => "call.in-progress.error-vapifault-vapi-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultWellsaidVoiceFailed => "call.in-progress.error-vapifault-wellsaid-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerDied => "call.in-progress.error-vapifault-worker-died",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerNotAvailable => "call.in-progress.error-vapifault-worker-not-available",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed => "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai401Unauthorized => "call.in-progress.error-vapifault-xai-401-unauthorized",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai403ModelAccessDenied => "call.in-progress.error-vapifault-xai-403-model-access-denied",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai429ExceededQuota => "call.in-progress.error-vapifault-xai-429-exceeded-quota",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed => "call.in-progress.error-vapifault-xai-transcriber-auth-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberFailed => "call.in-progress.error-vapifault-xai-transcriber-failed",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig => "call.in-progress.error-vapifault-xai-transcriber-invalid-config",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited => "call.in-progress.error-vapifault-xai-transcriber-rate-limited",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberServerError => "call.in-progress.error-vapifault-xai-transcriber-server-error",
                ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiVoiceFailed => "call.in-progress.error-vapifault-xai-voice-failed",
                ProviderFailedDetailsReason.CallInProgressErrorWarmTransferAssistantCancelled => "call.in-progress.error-warm-transfer-assistant-cancelled",
                ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMaxDuration => "call.in-progress.error-warm-transfer-max-duration",
                ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMicrophoneTimeout => "call.in-progress.error-warm-transfer-microphone-timeout",
                ProviderFailedDetailsReason.CallInProgressErrorWarmTransferSilenceTimeout => "call.in-progress.error-warm-transfer-silence-timeout",
                ProviderFailedDetailsReason.CallInProgressGuardrailBlocked => "call.in-progress.guardrail-blocked",
                ProviderFailedDetailsReason.CallInProgressSipCompletedCall => "call.in-progress.sip-completed-call",
                ProviderFailedDetailsReason.CallInProgressTwilioCompletedCall => "call.in-progress.twilio-completed-call",
                ProviderFailedDetailsReason.CallRingingErrorSipInboundCallFailedToConnect => "call.ringing.error-sip-inbound-call-failed-to-connect",
                ProviderFailedDetailsReason.CallRingingHookExecutedSay => "call.ringing.hook-executed-say",
                ProviderFailedDetailsReason.CallRingingHookExecutedTransfer => "call.ringing.hook-executed-transfer",
                ProviderFailedDetailsReason.CallRingingSipInboundCallerHungupBeforeCallConnect => "call.ringing.sip-inbound-caller-hungup-before-call-connect",
                ProviderFailedDetailsReason.CallStartAssistantVersionErrorValidation => "call.start.assistant-version-error-validation",
                ProviderFailedDetailsReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent => "call.start.error-enterprise-feature-not-available-recording-consent",
                ProviderFailedDetailsReason.CallStartErrorFraudCheckFailed => "call.start.error-fraud-check-failed",
                ProviderFailedDetailsReason.CallStartErrorGetAssistant => "call.start.error-get-assistant",
                ProviderFailedDetailsReason.CallStartErrorGetCustomer => "call.start.error-get-customer",
                ProviderFailedDetailsReason.CallStartErrorGetPhoneNumber => "call.start.error-get-phone-number",
                ProviderFailedDetailsReason.CallStartErrorGetResourcesValidation => "call.start.error-get-resources-validation",
                ProviderFailedDetailsReason.CallStartErrorGetTransport => "call.start.error-get-transport",
                ProviderFailedDetailsReason.CallStartErrorSubscriptionConcurrencyLimitReached => "call.start.error-subscription-concurrency-limit-reached",
                ProviderFailedDetailsReason.CallStartErrorSubscriptionFrozen => "call.start.error-subscription-frozen",
                ProviderFailedDetailsReason.CallStartErrorSubscriptionInsufficientCredits => "call.start.error-subscription-insufficient-credits",
                ProviderFailedDetailsReason.CallStartErrorSubscriptionUpgradeFailed => "call.start.error-subscription-upgrade-failed",
                ProviderFailedDetailsReason.CallStartErrorSubscriptionWalletDoesNotExist => "call.start.error-subscription-wallet-does-not-exist",
                ProviderFailedDetailsReason.CallStartErrorTwilioCredentialRejected => "call.start.error-twilio-credential-rejected",
                ProviderFailedDetailsReason.CallStartErrorVapiNumberInternational => "call.start.error-vapi-number-international",
                ProviderFailedDetailsReason.CallStartErrorVapiNumberOutboundDailyLimit => "call.start.error-vapi-number-outbound-daily-limit",
                ProviderFailedDetailsReason.CallStartErrorVapifaultDatabaseError => "call.start.error-vapifault-database-error",
                ProviderFailedDetailsReason.CallStartErrorVapifaultGetOrg => "call.start.error-vapifault-get-org",
                ProviderFailedDetailsReason.CallStartErrorVapifaultGetSubscription => "call.start.error-vapifault-get-subscription",
                ProviderFailedDetailsReason.CallStartErrorVapifaultWorkerNotAvailable => "call.start.error-vapifault-worker-not-available",
                ProviderFailedDetailsReason.CallStartSquadVersionErrorValidation => "call.start.squad-version-error-validation",
                ProviderFailedDetailsReason.CustomerBusy => "customer-busy",
                ProviderFailedDetailsReason.CustomerDidNotAnswer => "customer-did-not-answer",
                ProviderFailedDetailsReason.CustomerDidNotGiveMicrophonePermission => "customer-did-not-give-microphone-permission",
                ProviderFailedDetailsReason.CustomerEndedCall => "customer-ended-call",
                ProviderFailedDetailsReason.CustomerEndedCallAfterWarmTransferAttempt => "customer-ended-call-after-warm-transfer-attempt",
                ProviderFailedDetailsReason.CustomerEndedCallBeforeWarmTransfer => "customer-ended-call-before-warm-transfer",
                ProviderFailedDetailsReason.CustomerEndedCallDuringTransfer => "customer-ended-call-during-transfer",
                ProviderFailedDetailsReason.ExceededMaxDuration => "exceeded-max-duration",
                ProviderFailedDetailsReason.ManuallyCanceled => "manually-canceled",
                ProviderFailedDetailsReason.PhoneCallProviderBypassEnabledButNoCallReceived => "phone-call-provider-bypass-enabled-but-no-call-received",
                ProviderFailedDetailsReason.PhoneCallProviderClosedWebsocket => "phone-call-provider-closed-websocket",
                ProviderFailedDetailsReason.PipelineErrorAnthropic400BadRequestValidationFailed => "pipeline-error-anthropic-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorAnthropic401Unauthorized => "pipeline-error-anthropic-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorAnthropic403ModelAccessDenied => "pipeline-error-anthropic-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorAnthropic429ExceededQuota => "pipeline-error-anthropic-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorAnthropic500ServerError => "pipeline-error-anthropic-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorAnthropic503ServerOverloadedError => "pipeline-error-anthropic-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed => "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock401Unauthorized => "pipeline-error-anthropic-bedrock-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock403ModelAccessDenied => "pipeline-error-anthropic-bedrock-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock429ExceededQuota => "pipeline-error-anthropic-bedrock-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock500ServerError => "pipeline-error-anthropic-bedrock-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock503ServerOverloadedError => "pipeline-error-anthropic-bedrock-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorAnthropicBedrockLlmFailed => "pipeline-error-anthropic-bedrock-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorAnthropicLlmFailed => "pipeline-error-anthropic-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed => "pipeline-error-anthropic-vertex-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorAnthropicVertex401Unauthorized => "pipeline-error-anthropic-vertex-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorAnthropicVertex403ModelAccessDenied => "pipeline-error-anthropic-vertex-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorAnthropicVertex429ExceededQuota => "pipeline-error-anthropic-vertex-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorAnthropicVertex500ServerError => "pipeline-error-anthropic-vertex-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorAnthropicVertex503ServerOverloadedError => "pipeline-error-anthropic-vertex-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorAnthropicVertexLlmFailed => "pipeline-error-anthropic-vertex-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorAnyscale400BadRequestValidationFailed => "pipeline-error-anyscale-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorAnyscale401Unauthorized => "pipeline-error-anyscale-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorAnyscale403ModelAccessDenied => "pipeline-error-anyscale-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorAnyscale429ExceededQuota => "pipeline-error-anyscale-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorAnyscale500ServerError => "pipeline-error-anyscale-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorAnyscale503ServerOverloadedError => "pipeline-error-anyscale-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorAnyscaleLlmFailed => "pipeline-error-anyscale-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400InsufficentFunds => "pipeline-error-assembly-ai-returning-400-insufficent-funds",
                ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature => "pipeline-error-assembly-ai-returning-400-paid-only-feature",
                ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning401InvalidCredentials => "pipeline-error-assembly-ai-returning-401-invalid-credentials",
                ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500InvalidSchema => "pipeline-error-assembly-ai-returning-500-invalid-schema",
                ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed => "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed",
                ProviderFailedDetailsReason.PipelineErrorAssemblyAiTranscriberFailed => "pipeline-error-assembly-ai-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorAssemblyAiVoiceFailed => "pipeline-error-assembly-ai-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorAzureOpenai400BadRequestValidationFailed => "pipeline-error-azure-openai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorAzureOpenai401Unauthorized => "pipeline-error-azure-openai-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorAzureOpenai403ModelAccessDenied => "pipeline-error-azure-openai-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorAzureOpenai429ExceededQuota => "pipeline-error-azure-openai-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorAzureOpenai500ServerError => "pipeline-error-azure-openai-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorAzureOpenai503ServerOverloadedError => "pipeline-error-azure-openai-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorAzureOpenaiLlmFailed => "pipeline-error-azure-openai-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorAzureSpeechTranscriberFailed => "pipeline-error-azure-speech-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorAzureVoiceFailed => "pipeline-error-azure-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorBaseten400BadRequestValidationFailed => "pipeline-error-baseten-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorBaseten401Unauthorized => "pipeline-error-baseten-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorBaseten403ModelAccessDenied => "pipeline-error-baseten-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorBaseten429ExceededQuota => "pipeline-error-baseten-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorBaseten500ServerError => "pipeline-error-baseten-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorBaseten503ServerOverloadedError => "pipeline-error-baseten-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorBasetenLlmFailed => "pipeline-error-baseten-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorCartesia500ServerError => "pipeline-error-cartesia-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorCartesia502ServerError => "pipeline-error-cartesia-502-server-error",
                ProviderFailedDetailsReason.PipelineErrorCartesia503ServerError => "pipeline-error-cartesia-503-server-error",
                ProviderFailedDetailsReason.PipelineErrorCartesia522ServerError => "pipeline-error-cartesia-522-server-error",
                ProviderFailedDetailsReason.PipelineErrorCartesiaRequestedPayment => "pipeline-error-cartesia-requested-payment",
                ProviderFailedDetailsReason.PipelineErrorCartesiaSocketHangUp => "pipeline-error-cartesia-socket-hang-up",
                ProviderFailedDetailsReason.PipelineErrorCartesiaTranscriberFailed => "pipeline-error-cartesia-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorCartesiaVoiceFailed => "pipeline-error-cartesia-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorCerebras400BadRequestValidationFailed => "pipeline-error-cerebras-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorCerebras401Unauthorized => "pipeline-error-cerebras-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorCerebras403ModelAccessDenied => "pipeline-error-cerebras-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorCerebras429ExceededQuota => "pipeline-error-cerebras-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorCerebras500ServerError => "pipeline-error-cerebras-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorCerebras503ServerOverloadedError => "pipeline-error-cerebras-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorCerebrasLlmFailed => "pipeline-error-cerebras-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorCustomLlm400BadRequestValidationFailed => "pipeline-error-custom-llm-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorCustomLlm401Unauthorized => "pipeline-error-custom-llm-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorCustomLlm403ModelAccessDenied => "pipeline-error-custom-llm-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorCustomLlm429ExceededQuota => "pipeline-error-custom-llm-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorCustomLlm500ServerError => "pipeline-error-custom-llm-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorCustomLlm503ServerOverloadedError => "pipeline-error-custom-llm-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorCustomLlmLlmFailed => "pipeline-error-custom-llm-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorCustomTranscriberFailed => "pipeline-error-custom-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorCustomVoiceFailed => "pipeline-error-custom-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorDeepSeek400BadRequestValidationFailed => "pipeline-error-deep-seek-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorDeepSeek401Unauthorized => "pipeline-error-deep-seek-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorDeepSeek403ModelAccessDenied => "pipeline-error-deep-seek-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorDeepSeek429ExceededQuota => "pipeline-error-deep-seek-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorDeepSeek500ServerError => "pipeline-error-deep-seek-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorDeepSeek503ServerOverloadedError => "pipeline-error-deep-seek-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorDeepSeekLlmFailed => "pipeline-error-deep-seek-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination => "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturning401InvalidCredentials => "pipeline-error-deepgram-returning-401-invalid-credentials",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturning403ModelAccessDenied => "pipeline-error-deepgram-returning-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturning404NotFound => "pipeline-error-deepgram-returning-404-not-found",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturning500InvalidJson => "pipeline-error-deepgram-returning-500-invalid-json",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach => "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502NetworkError => "pipeline-error-deepgram-returning-502-network-error",
                ProviderFailedDetailsReason.PipelineErrorDeepgramReturningEconnreset => "pipeline-error-deepgram-returning-econnreset",
                ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberApiKeyMissing => "pipeline-error-deepgram-transcriber-api-key-missing",
                ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberFailed => "pipeline-error-deepgram-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorDeepgramVoiceFailed => "pipeline-error-deepgram-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorDeepinfra400BadRequestValidationFailed => "pipeline-error-deepinfra-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorDeepinfra401Unauthorized => "pipeline-error-deepinfra-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorDeepinfra403ModelAccessDenied => "pipeline-error-deepinfra-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorDeepinfra429ExceededQuota => "pipeline-error-deepinfra-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorDeepinfra500ServerError => "pipeline-error-deepinfra-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorDeepinfra503ServerOverloadedError => "pipeline-error-deepinfra-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorDeepinfraLlmFailed => "pipeline-error-deepinfra-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorElevenLabs500ServerError => "pipeline-error-eleven-labs-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorElevenLabs503ServerError => "pipeline-error-eleven-labs-503-server-error",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedAccountInProbation => "pipeline-error-eleven-labs-blocked-account-in-probation",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade => "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy => "pipeline-error-eleven-labs-blocked-content-against-their-policy",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade => "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade => "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification => "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidApiKey => "pipeline-error-eleven-labs-invalid-api-key",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidVoiceSamples => "pipeline-error-eleven-labs-invalid-voice-samples",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded => "pipeline-error-eleven-labs-max-character-limit-exceeded",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone => "pipeline-error-eleven-labs-missing-samples-for-voice-clone",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus => "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsQuotaExceeded => "pipeline-error-eleven-labs-quota-exceeded",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade => "pipeline-error-eleven-labs-system-busy-and-requested-upgrade",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsTranscriberFailed => "pipeline-error-eleven-labs-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedAccess => "pipeline-error-eleven-labs-unauthorized-access",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedToAccessModel => "pipeline-error-eleven-labs-unauthorized-to-access-model",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsUnsupportedModel => "pipeline-error-eleven-labs-unsupported-model",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner => "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceDisabledByOwner => "pipeline-error-eleven-labs-voice-disabled-by-owner",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceFailed => "pipeline-error-eleven-labs-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers => "pipeline-error-eleven-labs-voice-not-allowed-for-free-users",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTuned => "pipeline-error-eleven-labs-voice-not-fine-tuned",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed => "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
                ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFound => "pipeline-error-eleven-labs-voice-not-found",
                ProviderFailedDetailsReason.PipelineErrorGladiaTranscriberFailed => "pipeline-error-gladia-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorGoogle400BadRequestValidationFailed => "pipeline-error-google-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorGoogle401Unauthorized => "pipeline-error-google-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorGoogle403ModelAccessDenied => "pipeline-error-google-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorGoogle429ExceededQuota => "pipeline-error-google-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorGoogle500ServerError => "pipeline-error-google-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorGoogle503ServerOverloadedError => "pipeline-error-google-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorGoogleLlmFailed => "pipeline-error-google-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorGoogleTranscriberFailed => "pipeline-error-google-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorGroq400BadRequestValidationFailed => "pipeline-error-groq-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorGroq401Unauthorized => "pipeline-error-groq-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorGroq403ModelAccessDenied => "pipeline-error-groq-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorGroq429ExceededQuota => "pipeline-error-groq-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorGroq500ServerError => "pipeline-error-groq-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorGroq503ServerOverloadedError => "pipeline-error-groq-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorGroqLlmFailed => "pipeline-error-groq-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorHumeVoiceFailed => "pipeline-error-hume-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorInflectionAi400BadRequestValidationFailed => "pipeline-error-inflection-ai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorInflectionAi401Unauthorized => "pipeline-error-inflection-ai-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorInflectionAi403ModelAccessDenied => "pipeline-error-inflection-ai-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorInflectionAi429ExceededQuota => "pipeline-error-inflection-ai-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorInflectionAi500ServerError => "pipeline-error-inflection-ai-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorInflectionAi503ServerOverloadedError => "pipeline-error-inflection-ai-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorInflectionAiLlmFailed => "pipeline-error-inflection-ai-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorInworldVoiceFailed => "pipeline-error-inworld-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorLmntVoiceFailed => "pipeline-error-lmnt-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceFailed => "pipeline-error-microsoft-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceRequestCanceled => "pipeline-error-microsoft-voice-request-canceled",
                ProviderFailedDetailsReason.PipelineErrorMinimax400BadRequestValidationFailed => "pipeline-error-minimax-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorMinimax401Unauthorized => "pipeline-error-minimax-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorMinimax403ModelAccessDenied => "pipeline-error-minimax-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorMinimax429ExceededQuota => "pipeline-error-minimax-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorMinimax500ServerError => "pipeline-error-minimax-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorMinimax503ServerOverloadedError => "pipeline-error-minimax-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorMinimaxLlmFailed => "pipeline-error-minimax-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorMinimaxVoiceFailed => "pipeline-error-minimax-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorMistral400BadRequestValidationFailed => "pipeline-error-mistral-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorMistral401Unauthorized => "pipeline-error-mistral-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorMistral403ModelAccessDenied => "pipeline-error-mistral-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorMistral429ExceededQuota => "pipeline-error-mistral-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorMistral500ServerError => "pipeline-error-mistral-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorMistral503ServerOverloadedError => "pipeline-error-mistral-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorMistralLlmFailed => "pipeline-error-mistral-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorNeuphonicVoiceFailed => "pipeline-error-neuphonic-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorOpenai400BadRequestValidationFailed => "pipeline-error-openai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorOpenai401AccountNotInOrganization => "pipeline-error-openai-401-account-not-in-organization",
                ProviderFailedDetailsReason.PipelineErrorOpenai401IncorrectApiKey => "pipeline-error-openai-401-incorrect-api-key",
                ProviderFailedDetailsReason.PipelineErrorOpenai401Unauthorized => "pipeline-error-openai-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorOpenai403ModelAccessDenied => "pipeline-error-openai-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorOpenai429ExceededQuota => "pipeline-error-openai-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorOpenai429RateLimitReached => "pipeline-error-openai-429-rate-limit-reached",
                ProviderFailedDetailsReason.PipelineErrorOpenai500ServerError => "pipeline-error-openai-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorOpenai503ServerOverloadedError => "pipeline-error-openai-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorOpenaiLlmFailed => "pipeline-error-openai-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorOpenaiTranscriberFailed => "pipeline-error-openai-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorOpenaiVoiceFailed => "pipeline-error-openai-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorOpenrouter400BadRequestValidationFailed => "pipeline-error-openrouter-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorOpenrouter401Unauthorized => "pipeline-error-openrouter-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorOpenrouter403ModelAccessDenied => "pipeline-error-openrouter-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorOpenrouter429ExceededQuota => "pipeline-error-openrouter-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorOpenrouter500ServerError => "pipeline-error-openrouter-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorOpenrouter503ServerOverloadedError => "pipeline-error-openrouter-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorOpenrouterLlmFailed => "pipeline-error-openrouter-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorPerplexityAi400BadRequestValidationFailed => "pipeline-error-perplexity-ai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorPerplexityAi401Unauthorized => "pipeline-error-perplexity-ai-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorPerplexityAi403ModelAccessDenied => "pipeline-error-perplexity-ai-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorPerplexityAi429ExceededQuota => "pipeline-error-perplexity-ai-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorPerplexityAi500ServerError => "pipeline-error-perplexity-ai-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorPerplexityAi503ServerOverloadedError => "pipeline-error-perplexity-ai-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorPerplexityAiLlmFailed => "pipeline-error-perplexity-ai-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorPlayht401Unauthorized => "pipeline-error-playht-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable => "pipeline-error-playht-403-forbidden-api-access-not-available",
                ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenOutOfCharacters => "pipeline-error-playht-403-forbidden-out-of-characters",
                ProviderFailedDetailsReason.PipelineErrorPlayht429ExceededQuota => "pipeline-error-playht-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorPlayht502GatewayError => "pipeline-error-playht-502-gateway-error",
                ProviderFailedDetailsReason.PipelineErrorPlayht504GatewayError => "pipeline-error-playht-504-gateway-error",
                ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidEmotion => "pipeline-error-playht-invalid-emotion",
                ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidVoice => "pipeline-error-playht-invalid-voice",
                ProviderFailedDetailsReason.PipelineErrorPlayhtOutOfCredits => "pipeline-error-playht-out-of-credits",
                ProviderFailedDetailsReason.PipelineErrorPlayhtRequestTimedOut => "pipeline-error-playht-request-timed-out",
                ProviderFailedDetailsReason.PipelineErrorPlayhtUnexpectedError => "pipeline-error-playht-unexpected-error",
                ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceFailed => "pipeline-error-playht-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri => "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri",
                ProviderFailedDetailsReason.PipelineErrorReson8TranscriberAuthFailed => "pipeline-error-reson8-transcriber-auth-failed",
                ProviderFailedDetailsReason.PipelineErrorReson8TranscriberClosed => "pipeline-error-reson8-transcriber-closed",
                ProviderFailedDetailsReason.PipelineErrorReson8TranscriberFailed => "pipeline-error-reson8-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorReson8TranscriberInvalidConfig => "pipeline-error-reson8-transcriber-invalid-config",
                ProviderFailedDetailsReason.PipelineErrorReson8TranscriberRateLimited => "pipeline-error-reson8-transcriber-rate-limited",
                ProviderFailedDetailsReason.PipelineErrorRimeAiLlmFailed => "pipeline-error-rime-ai-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorRimeAiVoiceFailed => "pipeline-error-rime-ai-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorRunpod400BadRequestValidationFailed => "pipeline-error-runpod-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorRunpod401Unauthorized => "pipeline-error-runpod-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorRunpod403ModelAccessDenied => "pipeline-error-runpod-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorRunpod429ExceededQuota => "pipeline-error-runpod-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorRunpod500ServerError => "pipeline-error-runpod-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorRunpod503ServerOverloadedError => "pipeline-error-runpod-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorRunpodLlmFailed => "pipeline-error-runpod-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorSesameVoiceFailed => "pipeline-error-sesame-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorSmallestAiVoiceFailed => "pipeline-error-smallest-ai-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberAuthFailed => "pipeline-error-soniox-transcriber-auth-failed",
                ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberFailed => "pipeline-error-soniox-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberInvalidConfig => "pipeline-error-soniox-transcriber-invalid-config",
                ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberRateLimited => "pipeline-error-soniox-transcriber-rate-limited",
                ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberServerError => "pipeline-error-soniox-transcriber-server-error",
                ProviderFailedDetailsReason.PipelineErrorSpeechmaticsTranscriberFailed => "pipeline-error-speechmatics-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorTalkscriberTranscriberFailed => "pipeline-error-talkscriber-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorTavusVideoFailed => "pipeline-error-tavus-video-failed",
                ProviderFailedDetailsReason.PipelineErrorTogetherAi400BadRequestValidationFailed => "pipeline-error-together-ai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorTogetherAi401Unauthorized => "pipeline-error-together-ai-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorTogetherAi403ModelAccessDenied => "pipeline-error-together-ai-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorTogetherAi429ExceededQuota => "pipeline-error-together-ai-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorTogetherAi500ServerError => "pipeline-error-together-ai-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorTogetherAi503ServerOverloadedError => "pipeline-error-together-ai-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorTogetherAiLlmFailed => "pipeline-error-together-ai-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorVapi400BadRequestValidationFailed => "pipeline-error-vapi-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorVapi401Unauthorized => "pipeline-error-vapi-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorVapi403ModelAccessDenied => "pipeline-error-vapi-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorVapi429ExceededQuota => "pipeline-error-vapi-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorVapi500ServerError => "pipeline-error-vapi-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorVapi503ServerOverloadedError => "pipeline-error-vapi-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorVapiLlmFailed => "pipeline-error-vapi-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorVapiTranscriberFailed => "pipeline-error-vapi-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorVapiVoiceFailed => "pipeline-error-vapi-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorWellsaidVoiceFailed => "pipeline-error-wellsaid-voice-failed",
                ProviderFailedDetailsReason.PipelineErrorXai400BadRequestValidationFailed => "pipeline-error-xai-400-bad-request-validation-failed",
                ProviderFailedDetailsReason.PipelineErrorXai401Unauthorized => "pipeline-error-xai-401-unauthorized",
                ProviderFailedDetailsReason.PipelineErrorXai403ModelAccessDenied => "pipeline-error-xai-403-model-access-denied",
                ProviderFailedDetailsReason.PipelineErrorXai429ExceededQuota => "pipeline-error-xai-429-exceeded-quota",
                ProviderFailedDetailsReason.PipelineErrorXai500ServerError => "pipeline-error-xai-500-server-error",
                ProviderFailedDetailsReason.PipelineErrorXai503ServerOverloadedError => "pipeline-error-xai-503-server-overloaded-error",
                ProviderFailedDetailsReason.PipelineErrorXaiLlmFailed => "pipeline-error-xai-llm-failed",
                ProviderFailedDetailsReason.PipelineErrorXaiTranscriberAuthFailed => "pipeline-error-xai-transcriber-auth-failed",
                ProviderFailedDetailsReason.PipelineErrorXaiTranscriberFailed => "pipeline-error-xai-transcriber-failed",
                ProviderFailedDetailsReason.PipelineErrorXaiTranscriberInvalidConfig => "pipeline-error-xai-transcriber-invalid-config",
                ProviderFailedDetailsReason.PipelineErrorXaiTranscriberRateLimited => "pipeline-error-xai-transcriber-rate-limited",
                ProviderFailedDetailsReason.PipelineErrorXaiTranscriberServerError => "pipeline-error-xai-transcriber-server-error",
                ProviderFailedDetailsReason.PipelineErrorXaiVoiceFailed => "pipeline-error-xai-voice-failed",
                ProviderFailedDetailsReason.ScheduledCallDeleted => "scheduled-call-deleted",
                ProviderFailedDetailsReason.SilenceTimedOut => "silence-timed-out",
                ProviderFailedDetailsReason.SipOutboundCarrierReleasedCall => "sip-outbound-carrier-released-call",
                ProviderFailedDetailsReason.SipOutboundUnallocatedNumber => "sip-outbound-unallocated-number",
                ProviderFailedDetailsReason.TwilioFailedToConnectCall => "twilio-failed-to-connect-call",
                ProviderFailedDetailsReason.TwilioReportedCustomerMisdialed => "twilio-reported-customer-misdialed",
                ProviderFailedDetailsReason.Voicemail => "voicemail",
                ProviderFailedDetailsReason.VonageCompleted => "vonage-completed",
                ProviderFailedDetailsReason.VonageDisconnected => "vonage-disconnected",
                ProviderFailedDetailsReason.VonageFailedToConnectCall => "vonage-failed-to-connect-call",
                ProviderFailedDetailsReason.VonageRejected => "vonage-rejected",
                ProviderFailedDetailsReason.WorkerShutdown => "worker-shutdown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProviderFailedDetailsReason? ToEnum(string value)
        {
            return value switch
            {
                "assistant-ended-call" => ProviderFailedDetailsReason.AssistantEndedCall,
                "assistant-ended-call-after-message-spoken" => ProviderFailedDetailsReason.AssistantEndedCallAfterMessageSpoken,
                "assistant-ended-call-with-hangup-task" => ProviderFailedDetailsReason.AssistantEndedCallWithHangupTask,
                "assistant-forwarded-call" => ProviderFailedDetailsReason.AssistantForwardedCall,
                "assistant-join-timed-out" => ProviderFailedDetailsReason.AssistantJoinTimedOut,
                "assistant-not-found" => ProviderFailedDetailsReason.AssistantNotFound,
                "assistant-not-valid" => ProviderFailedDetailsReason.AssistantNotValid,
                "assistant-request-failed" => ProviderFailedDetailsReason.AssistantRequestFailed,
                "assistant-request-returned-error" => ProviderFailedDetailsReason.AssistantRequestReturnedError,
                "assistant-request-returned-forwarding-phone-number" => ProviderFailedDetailsReason.AssistantRequestReturnedForwardingPhoneNumber,
                "assistant-request-returned-invalid-assistant" => ProviderFailedDetailsReason.AssistantRequestReturnedInvalidAssistant,
                "assistant-request-returned-no-assistant" => ProviderFailedDetailsReason.AssistantRequestReturnedNoAssistant,
                "assistant-request-returned-unspeakable-error" => ProviderFailedDetailsReason.AssistantRequestReturnedUnspeakableError,
                "assistant-said-end-call-phrase" => ProviderFailedDetailsReason.AssistantSaidEndCallPhrase,
                "call-deleted" => ProviderFailedDetailsReason.CallDeleted,
                "call-start-error-neither-assistant-nor-server-set" => ProviderFailedDetailsReason.CallStartErrorNeitherAssistantNorServerSet,
                "call.ending.hook-executed-say" => ProviderFailedDetailsReason.CallEndingHookExecutedSay,
                "call.ending.hook-executed-transfer" => ProviderFailedDetailsReason.CallEndingHookExecutedTransfer,
                "call.forwarding.no-answer" => ProviderFailedDetailsReason.CallForwardingNoAnswer,
                "call.forwarding.operator-busy" => ProviderFailedDetailsReason.CallForwardingOperatorBusy,
                "call.in-progress.error-assistant-did-not-receive-customer-audio" => ProviderFailedDetailsReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio,
                "call.in-progress.error-configfault-model-unsupported-in-squad" => ProviderFailedDetailsReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad,
                "call.in-progress.error-configfault-transport-unsupported-for-model" => ProviderFailedDetailsReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel,
                "call.in-progress.error-pipeline-no-available-llm-model" => ProviderFailedDetailsReason.CallInProgressErrorPipelineNoAvailableLlmModel,
                "call.in-progress.error-pipeline-ws-model-connection-failed" => ProviderFailedDetailsReason.CallInProgressErrorPipelineWsModelConnectionFailed,
                "call.in-progress.error-providerfault-anthropic-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic500ServerError,
                "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError,
                "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError,
                "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError,
                "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed,
                "call.in-progress.error-providerfault-anthropic-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicLlmFailed,
                "call.in-progress.error-providerfault-anthropic-vertex-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError,
                "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError,
                "call.in-progress.error-providerfault-anthropic-vertex-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed,
                "call.in-progress.error-providerfault-anyscale-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale500ServerError,
                "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError,
                "call.in-progress.error-providerfault-anyscale-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed,
                "call.in-progress.error-providerfault-azure-openai-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError,
                "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError,
                "call.in-progress.error-providerfault-azure-openai-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed,
                "call.in-progress.error-providerfault-baseten-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten500ServerError,
                "call.in-progress.error-providerfault-baseten-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError,
                "call.in-progress.error-providerfault-baseten-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBasetenLlmFailed,
                "call.in-progress.error-providerfault-cartesia-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia500ServerError,
                "call.in-progress.error-providerfault-cartesia-502-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia502ServerError,
                "call.in-progress.error-providerfault-cartesia-503-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia503ServerError,
                "call.in-progress.error-providerfault-cartesia-522-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia522ServerError,
                "call.in-progress.error-providerfault-cerebras-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras500ServerError,
                "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError,
                "call.in-progress.error-providerfault-cerebras-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebrasLlmFailed,
                "call.in-progress.error-providerfault-custom-llm-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm500ServerError,
                "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError,
                "call.in-progress.error-providerfault-custom-llm-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed,
                "call.in-progress.error-providerfault-deep-seek-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek500ServerError,
                "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError,
                "call.in-progress.error-providerfault-deep-seek-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed,
                "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson,
                "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach,
                "call.in-progress.error-providerfault-deepgram-returning-502-network-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError,
                "call.in-progress.error-providerfault-deepinfra-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra500ServerError,
                "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError,
                "call.in-progress.error-providerfault-deepinfra-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed,
                "call.in-progress.error-providerfault-eleven-labs-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs500ServerError,
                "call.in-progress.error-providerfault-eleven-labs-503-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs503ServerError,
                "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
                "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade,
                "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner,
                "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner,
                "call.in-progress.error-providerfault-google-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle500ServerError,
                "call.in-progress.error-providerfault-google-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError,
                "call.in-progress.error-providerfault-google-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogleLlmFailed,
                "call.in-progress.error-providerfault-groq-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq500ServerError,
                "call.in-progress.error-providerfault-groq-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError,
                "call.in-progress.error-providerfault-groq-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroqLlmFailed,
                "call.in-progress.error-providerfault-inflection-ai-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi500ServerError,
                "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError,
                "call.in-progress.error-providerfault-inflection-ai-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed,
                "call.in-progress.error-providerfault-minimax-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax500ServerError,
                "call.in-progress.error-providerfault-minimax-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError,
                "call.in-progress.error-providerfault-minimax-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimaxLlmFailed,
                "call.in-progress.error-providerfault-mistral-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral500ServerError,
                "call.in-progress.error-providerfault-mistral-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError,
                "call.in-progress.error-providerfault-mistral-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistralLlmFailed,
                "call.in-progress.error-providerfault-openai-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai500ServerError,
                "call.in-progress.error-providerfault-openai-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError,
                "call.in-progress.error-providerfault-openai-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenaiLlmFailed,
                "call.in-progress.error-providerfault-openrouter-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter500ServerError,
                "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError,
                "call.in-progress.error-providerfault-openrouter-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed,
                "call.in-progress.error-providerfault-outbound-sip-403-forbidden" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden,
                "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired,
                "call.in-progress.error-providerfault-outbound-sip-408-request-timeout" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout,
                "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable,
                "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable,
                "call.in-progress.error-providerfault-perplexity-ai-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError,
                "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError,
                "call.in-progress.error-providerfault-perplexity-ai-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed,
                "call.in-progress.error-providerfault-phonic-realtime-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed,
                "call.in-progress.error-providerfault-playht-502-gateway-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht502GatewayError,
                "call.in-progress.error-providerfault-playht-504-gateway-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht504GatewayError,
                "call.in-progress.error-providerfault-rime-ai-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRimeAiLlmFailed,
                "call.in-progress.error-providerfault-runpod-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod500ServerError,
                "call.in-progress.error-providerfault-runpod-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError,
                "call.in-progress.error-providerfault-runpod-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpodLlmFailed,
                "call.in-progress.error-providerfault-together-ai-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi500ServerError,
                "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError,
                "call.in-progress.error-providerfault-together-ai-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed,
                "call.in-progress.error-providerfault-transport-never-connected" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTransportNeverConnected,
                "call.in-progress.error-providerfault-vapi-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi500ServerError,
                "call.in-progress.error-providerfault-vapi-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError,
                "call.in-progress.error-providerfault-vapi-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiLlmFailed,
                "call.in-progress.error-providerfault-vapi-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiTranscriberFailed,
                "call.in-progress.error-providerfault-vapi-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiVoiceFailed,
                "call.in-progress.error-providerfault-xai-500-server-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai500ServerError,
                "call.in-progress.error-providerfault-xai-503-server-overloaded-error" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError,
                "call.in-progress.error-providerfault-xai-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXaiLlmFailed,
                "call.in-progress.error-sip-inbound-call-failed-to-connect" => ProviderFailedDetailsReason.CallInProgressErrorSipInboundCallFailedToConnect,
                "call.in-progress.error-sip-outbound-call-failed-to-connect" => ProviderFailedDetailsReason.CallInProgressErrorSipOutboundCallFailedToConnect,
                "call.in-progress.error-transfer-failed" => ProviderFailedDetailsReason.CallInProgressErrorTransferFailed,
                "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-anthropic-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic401Unauthorized,
                "call.in-progress.error-vapifault-anthropic-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied,
                "call.in-progress.error-vapifault-anthropic-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota,
                "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized,
                "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied,
                "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota,
                "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized,
                "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied,
                "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota,
                "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-anyscale-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale401Unauthorized,
                "call.in-progress.error-vapifault-anyscale-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied,
                "call.in-progress.error-vapifault-anyscale-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota,
                "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds,
                "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature,
                "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials,
                "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema,
                "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed,
                "call.in-progress.error-vapifault-assembly-ai-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed,
                "call.in-progress.error-vapifault-assembly-ai-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed,
                "call.in-progress.error-vapifault-assistant-handoff-start-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed,
                "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-azure-openai-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized,
                "call.in-progress.error-vapifault-azure-openai-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied,
                "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota,
                "call.in-progress.error-vapifault-azure-speech-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed,
                "call.in-progress.error-vapifault-azure-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureVoiceFailed,
                "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-baseten-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten401Unauthorized,
                "call.in-progress.error-vapifault-baseten-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied,
                "call.in-progress.error-vapifault-baseten-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten429ExceededQuota,
                "call.in-progress.error-vapifault-call-start-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartFailed,
                "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing,
                "call.in-progress.error-vapifault-cartesia-requested-payment" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaRequestedPayment,
                "call.in-progress.error-vapifault-cartesia-socket-hang-up" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaSocketHangUp,
                "call.in-progress.error-vapifault-cartesia-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed,
                "call.in-progress.error-vapifault-cartesia-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaVoiceFailed,
                "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-cerebras-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras401Unauthorized,
                "call.in-progress.error-vapifault-cerebras-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied,
                "call.in-progress.error-vapifault-cerebras-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras429ExceededQuota,
                "call.in-progress.error-vapifault-chat-pipeline-failed-to-start" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultChatPipelineFailedToStart,
                "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-custom-llm-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized,
                "call.in-progress.error-vapifault-custom-llm-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied,
                "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota,
                "call.in-progress.error-vapifault-custom-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomTranscriberFailed,
                "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-deep-seek-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized,
                "call.in-progress.error-vapifault-deep-seek-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied,
                "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota,
                "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination,
                "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials,
                "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied,
                "call.in-progress.error-vapifault-deepgram-returning-404-not-found" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound,
                "call.in-progress.error-vapifault-deepgram-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed,
                "call.in-progress.error-vapifault-deepgram-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramVoiceFailed,
                "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-deepinfra-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized,
                "call.in-progress.error-vapifault-deepinfra-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied,
                "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota,
                "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation,
                "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
                "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy,
                "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade,
                "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
                "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
                "call.in-progress.error-vapifault-eleven-labs-invalid-api-key" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey,
                "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples,
                "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded,
                "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone,
                "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus,
                "call.in-progress.error-vapifault-eleven-labs-quota-exceeded" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded,
                "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade,
                "call.in-progress.error-vapifault-eleven-labs-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed,
                "call.in-progress.error-vapifault-eleven-labs-unauthorized-access" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess,
                "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel,
                "call.in-progress.error-vapifault-eleven-labs-unsupported-model" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel,
                "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner,
                "call.in-progress.error-vapifault-eleven-labs-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed,
                "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers,
                "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned,
                "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed,
                "call.in-progress.error-vapifault-eleven-labs-voice-not-found" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound,
                "call.in-progress.error-vapifault-gladia-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGladiaTranscriberFailed,
                "call.in-progress.error-vapifault-google-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-google-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle401Unauthorized,
                "call.in-progress.error-vapifault-google-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied,
                "call.in-progress.error-vapifault-google-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle429ExceededQuota,
                "call.in-progress.error-vapifault-google-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogleTranscriberFailed,
                "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-groq-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq401Unauthorized,
                "call.in-progress.error-vapifault-groq-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied,
                "call.in-progress.error-vapifault-groq-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq429ExceededQuota,
                "call.in-progress.error-vapifault-guardrail-evaluation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed,
                "call.in-progress.error-vapifault-guardrail-playback-timeout" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout,
                "call.in-progress.error-vapifault-hume-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultHumeVoiceFailed,
                "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-inflection-ai-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized,
                "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied,
                "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota,
                "call.in-progress.error-vapifault-inworld-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultInworldVoiceFailed,
                "call.in-progress.error-vapifault-lmnt-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultLmntVoiceFailed,
                "call.in-progress.error-vapifault-microsoft-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed,
                "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-minimax-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax401Unauthorized,
                "call.in-progress.error-vapifault-minimax-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied,
                "call.in-progress.error-vapifault-minimax-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax429ExceededQuota,
                "call.in-progress.error-vapifault-minimax-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimaxVoiceFailed,
                "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-mistral-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral401Unauthorized,
                "call.in-progress.error-vapifault-mistral-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied,
                "call.in-progress.error-vapifault-mistral-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral429ExceededQuota,
                "call.in-progress.error-vapifault-neuphonic-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed,
                "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-openai-401-account-not-in-organization" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization,
                "call.in-progress.error-vapifault-openai-401-incorrect-api-key" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey,
                "call.in-progress.error-vapifault-openai-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401Unauthorized,
                "call.in-progress.error-vapifault-openai-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied,
                "call.in-progress.error-vapifault-openai-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429ExceededQuota,
                "call.in-progress.error-vapifault-openai-429-rate-limit-reached" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429RateLimitReached,
                "call.in-progress.error-vapifault-openai-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed,
                "call.in-progress.error-vapifault-openai-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiVoiceFailed,
                "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-openrouter-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized,
                "call.in-progress.error-vapifault-openrouter-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied,
                "call.in-progress.error-vapifault-openrouter-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota,
                "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized,
                "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied,
                "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota,
                "call.in-progress.error-vapifault-phonic-not-available" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPhonicNotAvailable,
                "call.in-progress.error-vapifault-playht-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht401Unauthorized,
                "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable,
                "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters,
                "call.in-progress.error-vapifault-playht-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht429ExceededQuota,
                "call.in-progress.error-vapifault-playht-invalid-emotion" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion,
                "call.in-progress.error-vapifault-playht-invalid-voice" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidVoice,
                "call.in-progress.error-vapifault-playht-out-of-credits" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtOutOfCredits,
                "call.in-progress.error-vapifault-playht-request-timed-out" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut,
                "call.in-progress.error-vapifault-playht-unexpected-error" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtUnexpectedError,
                "call.in-progress.error-vapifault-playht-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceFailed,
                "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri,
                "call.in-progress.error-vapifault-reson8-transcriber-auth-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed,
                "call.in-progress.error-vapifault-reson8-transcriber-closed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberClosed,
                "call.in-progress.error-vapifault-reson8-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberFailed,
                "call.in-progress.error-vapifault-reson8-transcriber-invalid-config" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig,
                "call.in-progress.error-vapifault-reson8-transcriber-rate-limited" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited,
                "call.in-progress.error-vapifault-rime-ai-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultRimeAiVoiceFailed,
                "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-runpod-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod401Unauthorized,
                "call.in-progress.error-vapifault-runpod-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied,
                "call.in-progress.error-vapifault-runpod-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod429ExceededQuota,
                "call.in-progress.error-vapifault-sesame-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSesameVoiceFailed,
                "call.in-progress.error-vapifault-smallest-ai-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed,
                "call.in-progress.error-vapifault-soniox-transcriber-auth-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed,
                "call.in-progress.error-vapifault-soniox-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberFailed,
                "call.in-progress.error-vapifault-soniox-transcriber-invalid-config" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig,
                "call.in-progress.error-vapifault-soniox-transcriber-rate-limited" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited,
                "call.in-progress.error-vapifault-soniox-transcriber-server-error" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberServerError,
                "call.in-progress.error-vapifault-speechmatics-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed,
                "call.in-progress.error-vapifault-talkscriber-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed,
                "call.in-progress.error-vapifault-tavus-video-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTavusVideoFailed,
                "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-together-ai-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized,
                "call.in-progress.error-vapifault-together-ai-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied,
                "call.in-progress.error-vapifault-together-ai-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota,
                "call.in-progress.error-vapifault-transport-connected-but-call-not-active" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive,
                "call.in-progress.error-vapifault-transport-never-connected" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportNeverConnected,
                "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-vapi-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi401Unauthorized,
                "call.in-progress.error-vapifault-vapi-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied,
                "call.in-progress.error-vapifault-vapi-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi429ExceededQuota,
                "call.in-progress.error-vapifault-vapi-llm-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiLlmFailed,
                "call.in-progress.error-vapifault-vapi-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberFailed,
                "call.in-progress.error-vapifault-vapi-transcriber-retired-model" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel,
                "call.in-progress.error-vapifault-vapi-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiVoiceFailed,
                "call.in-progress.error-vapifault-wellsaid-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultWellsaidVoiceFailed,
                "call.in-progress.error-vapifault-worker-died" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerDied,
                "call.in-progress.error-vapifault-worker-not-available" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerNotAvailable,
                "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed,
                "call.in-progress.error-vapifault-xai-401-unauthorized" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai401Unauthorized,
                "call.in-progress.error-vapifault-xai-403-model-access-denied" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai403ModelAccessDenied,
                "call.in-progress.error-vapifault-xai-429-exceeded-quota" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai429ExceededQuota,
                "call.in-progress.error-vapifault-xai-transcriber-auth-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed,
                "call.in-progress.error-vapifault-xai-transcriber-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberFailed,
                "call.in-progress.error-vapifault-xai-transcriber-invalid-config" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig,
                "call.in-progress.error-vapifault-xai-transcriber-rate-limited" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited,
                "call.in-progress.error-vapifault-xai-transcriber-server-error" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberServerError,
                "call.in-progress.error-vapifault-xai-voice-failed" => ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiVoiceFailed,
                "call.in-progress.error-warm-transfer-assistant-cancelled" => ProviderFailedDetailsReason.CallInProgressErrorWarmTransferAssistantCancelled,
                "call.in-progress.error-warm-transfer-max-duration" => ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMaxDuration,
                "call.in-progress.error-warm-transfer-microphone-timeout" => ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMicrophoneTimeout,
                "call.in-progress.error-warm-transfer-silence-timeout" => ProviderFailedDetailsReason.CallInProgressErrorWarmTransferSilenceTimeout,
                "call.in-progress.guardrail-blocked" => ProviderFailedDetailsReason.CallInProgressGuardrailBlocked,
                "call.in-progress.sip-completed-call" => ProviderFailedDetailsReason.CallInProgressSipCompletedCall,
                "call.in-progress.twilio-completed-call" => ProviderFailedDetailsReason.CallInProgressTwilioCompletedCall,
                "call.ringing.error-sip-inbound-call-failed-to-connect" => ProviderFailedDetailsReason.CallRingingErrorSipInboundCallFailedToConnect,
                "call.ringing.hook-executed-say" => ProviderFailedDetailsReason.CallRingingHookExecutedSay,
                "call.ringing.hook-executed-transfer" => ProviderFailedDetailsReason.CallRingingHookExecutedTransfer,
                "call.ringing.sip-inbound-caller-hungup-before-call-connect" => ProviderFailedDetailsReason.CallRingingSipInboundCallerHungupBeforeCallConnect,
                "call.start.assistant-version-error-validation" => ProviderFailedDetailsReason.CallStartAssistantVersionErrorValidation,
                "call.start.error-enterprise-feature-not-available-recording-consent" => ProviderFailedDetailsReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent,
                "call.start.error-fraud-check-failed" => ProviderFailedDetailsReason.CallStartErrorFraudCheckFailed,
                "call.start.error-get-assistant" => ProviderFailedDetailsReason.CallStartErrorGetAssistant,
                "call.start.error-get-customer" => ProviderFailedDetailsReason.CallStartErrorGetCustomer,
                "call.start.error-get-phone-number" => ProviderFailedDetailsReason.CallStartErrorGetPhoneNumber,
                "call.start.error-get-resources-validation" => ProviderFailedDetailsReason.CallStartErrorGetResourcesValidation,
                "call.start.error-get-transport" => ProviderFailedDetailsReason.CallStartErrorGetTransport,
                "call.start.error-subscription-concurrency-limit-reached" => ProviderFailedDetailsReason.CallStartErrorSubscriptionConcurrencyLimitReached,
                "call.start.error-subscription-frozen" => ProviderFailedDetailsReason.CallStartErrorSubscriptionFrozen,
                "call.start.error-subscription-insufficient-credits" => ProviderFailedDetailsReason.CallStartErrorSubscriptionInsufficientCredits,
                "call.start.error-subscription-upgrade-failed" => ProviderFailedDetailsReason.CallStartErrorSubscriptionUpgradeFailed,
                "call.start.error-subscription-wallet-does-not-exist" => ProviderFailedDetailsReason.CallStartErrorSubscriptionWalletDoesNotExist,
                "call.start.error-twilio-credential-rejected" => ProviderFailedDetailsReason.CallStartErrorTwilioCredentialRejected,
                "call.start.error-vapi-number-international" => ProviderFailedDetailsReason.CallStartErrorVapiNumberInternational,
                "call.start.error-vapi-number-outbound-daily-limit" => ProviderFailedDetailsReason.CallStartErrorVapiNumberOutboundDailyLimit,
                "call.start.error-vapifault-database-error" => ProviderFailedDetailsReason.CallStartErrorVapifaultDatabaseError,
                "call.start.error-vapifault-get-org" => ProviderFailedDetailsReason.CallStartErrorVapifaultGetOrg,
                "call.start.error-vapifault-get-subscription" => ProviderFailedDetailsReason.CallStartErrorVapifaultGetSubscription,
                "call.start.error-vapifault-worker-not-available" => ProviderFailedDetailsReason.CallStartErrorVapifaultWorkerNotAvailable,
                "call.start.squad-version-error-validation" => ProviderFailedDetailsReason.CallStartSquadVersionErrorValidation,
                "customer-busy" => ProviderFailedDetailsReason.CustomerBusy,
                "customer-did-not-answer" => ProviderFailedDetailsReason.CustomerDidNotAnswer,
                "customer-did-not-give-microphone-permission" => ProviderFailedDetailsReason.CustomerDidNotGiveMicrophonePermission,
                "customer-ended-call" => ProviderFailedDetailsReason.CustomerEndedCall,
                "customer-ended-call-after-warm-transfer-attempt" => ProviderFailedDetailsReason.CustomerEndedCallAfterWarmTransferAttempt,
                "customer-ended-call-before-warm-transfer" => ProviderFailedDetailsReason.CustomerEndedCallBeforeWarmTransfer,
                "customer-ended-call-during-transfer" => ProviderFailedDetailsReason.CustomerEndedCallDuringTransfer,
                "exceeded-max-duration" => ProviderFailedDetailsReason.ExceededMaxDuration,
                "manually-canceled" => ProviderFailedDetailsReason.ManuallyCanceled,
                "phone-call-provider-bypass-enabled-but-no-call-received" => ProviderFailedDetailsReason.PhoneCallProviderBypassEnabledButNoCallReceived,
                "phone-call-provider-closed-websocket" => ProviderFailedDetailsReason.PhoneCallProviderClosedWebsocket,
                "pipeline-error-anthropic-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorAnthropic400BadRequestValidationFailed,
                "pipeline-error-anthropic-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorAnthropic401Unauthorized,
                "pipeline-error-anthropic-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorAnthropic403ModelAccessDenied,
                "pipeline-error-anthropic-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorAnthropic429ExceededQuota,
                "pipeline-error-anthropic-500-server-error" => ProviderFailedDetailsReason.PipelineErrorAnthropic500ServerError,
                "pipeline-error-anthropic-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorAnthropic503ServerOverloadedError,
                "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed,
                "pipeline-error-anthropic-bedrock-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock401Unauthorized,
                "pipeline-error-anthropic-bedrock-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock403ModelAccessDenied,
                "pipeline-error-anthropic-bedrock-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock429ExceededQuota,
                "pipeline-error-anthropic-bedrock-500-server-error" => ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock500ServerError,
                "pipeline-error-anthropic-bedrock-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock503ServerOverloadedError,
                "pipeline-error-anthropic-bedrock-llm-failed" => ProviderFailedDetailsReason.PipelineErrorAnthropicBedrockLlmFailed,
                "pipeline-error-anthropic-llm-failed" => ProviderFailedDetailsReason.PipelineErrorAnthropicLlmFailed,
                "pipeline-error-anthropic-vertex-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed,
                "pipeline-error-anthropic-vertex-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorAnthropicVertex401Unauthorized,
                "pipeline-error-anthropic-vertex-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorAnthropicVertex403ModelAccessDenied,
                "pipeline-error-anthropic-vertex-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorAnthropicVertex429ExceededQuota,
                "pipeline-error-anthropic-vertex-500-server-error" => ProviderFailedDetailsReason.PipelineErrorAnthropicVertex500ServerError,
                "pipeline-error-anthropic-vertex-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorAnthropicVertex503ServerOverloadedError,
                "pipeline-error-anthropic-vertex-llm-failed" => ProviderFailedDetailsReason.PipelineErrorAnthropicVertexLlmFailed,
                "pipeline-error-anyscale-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorAnyscale400BadRequestValidationFailed,
                "pipeline-error-anyscale-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorAnyscale401Unauthorized,
                "pipeline-error-anyscale-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorAnyscale403ModelAccessDenied,
                "pipeline-error-anyscale-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorAnyscale429ExceededQuota,
                "pipeline-error-anyscale-500-server-error" => ProviderFailedDetailsReason.PipelineErrorAnyscale500ServerError,
                "pipeline-error-anyscale-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorAnyscale503ServerOverloadedError,
                "pipeline-error-anyscale-llm-failed" => ProviderFailedDetailsReason.PipelineErrorAnyscaleLlmFailed,
                "pipeline-error-assembly-ai-returning-400-insufficent-funds" => ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400InsufficentFunds,
                "pipeline-error-assembly-ai-returning-400-paid-only-feature" => ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature,
                "pipeline-error-assembly-ai-returning-401-invalid-credentials" => ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning401InvalidCredentials,
                "pipeline-error-assembly-ai-returning-500-invalid-schema" => ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500InvalidSchema,
                "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed" => ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed,
                "pipeline-error-assembly-ai-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorAssemblyAiTranscriberFailed,
                "pipeline-error-assembly-ai-voice-failed" => ProviderFailedDetailsReason.PipelineErrorAssemblyAiVoiceFailed,
                "pipeline-error-azure-openai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorAzureOpenai400BadRequestValidationFailed,
                "pipeline-error-azure-openai-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorAzureOpenai401Unauthorized,
                "pipeline-error-azure-openai-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorAzureOpenai403ModelAccessDenied,
                "pipeline-error-azure-openai-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorAzureOpenai429ExceededQuota,
                "pipeline-error-azure-openai-500-server-error" => ProviderFailedDetailsReason.PipelineErrorAzureOpenai500ServerError,
                "pipeline-error-azure-openai-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorAzureOpenai503ServerOverloadedError,
                "pipeline-error-azure-openai-llm-failed" => ProviderFailedDetailsReason.PipelineErrorAzureOpenaiLlmFailed,
                "pipeline-error-azure-speech-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorAzureSpeechTranscriberFailed,
                "pipeline-error-azure-voice-failed" => ProviderFailedDetailsReason.PipelineErrorAzureVoiceFailed,
                "pipeline-error-baseten-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorBaseten400BadRequestValidationFailed,
                "pipeline-error-baseten-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorBaseten401Unauthorized,
                "pipeline-error-baseten-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorBaseten403ModelAccessDenied,
                "pipeline-error-baseten-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorBaseten429ExceededQuota,
                "pipeline-error-baseten-500-server-error" => ProviderFailedDetailsReason.PipelineErrorBaseten500ServerError,
                "pipeline-error-baseten-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorBaseten503ServerOverloadedError,
                "pipeline-error-baseten-llm-failed" => ProviderFailedDetailsReason.PipelineErrorBasetenLlmFailed,
                "pipeline-error-cartesia-500-server-error" => ProviderFailedDetailsReason.PipelineErrorCartesia500ServerError,
                "pipeline-error-cartesia-502-server-error" => ProviderFailedDetailsReason.PipelineErrorCartesia502ServerError,
                "pipeline-error-cartesia-503-server-error" => ProviderFailedDetailsReason.PipelineErrorCartesia503ServerError,
                "pipeline-error-cartesia-522-server-error" => ProviderFailedDetailsReason.PipelineErrorCartesia522ServerError,
                "pipeline-error-cartesia-requested-payment" => ProviderFailedDetailsReason.PipelineErrorCartesiaRequestedPayment,
                "pipeline-error-cartesia-socket-hang-up" => ProviderFailedDetailsReason.PipelineErrorCartesiaSocketHangUp,
                "pipeline-error-cartesia-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorCartesiaTranscriberFailed,
                "pipeline-error-cartesia-voice-failed" => ProviderFailedDetailsReason.PipelineErrorCartesiaVoiceFailed,
                "pipeline-error-cerebras-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorCerebras400BadRequestValidationFailed,
                "pipeline-error-cerebras-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorCerebras401Unauthorized,
                "pipeline-error-cerebras-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorCerebras403ModelAccessDenied,
                "pipeline-error-cerebras-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorCerebras429ExceededQuota,
                "pipeline-error-cerebras-500-server-error" => ProviderFailedDetailsReason.PipelineErrorCerebras500ServerError,
                "pipeline-error-cerebras-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorCerebras503ServerOverloadedError,
                "pipeline-error-cerebras-llm-failed" => ProviderFailedDetailsReason.PipelineErrorCerebrasLlmFailed,
                "pipeline-error-custom-llm-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorCustomLlm400BadRequestValidationFailed,
                "pipeline-error-custom-llm-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorCustomLlm401Unauthorized,
                "pipeline-error-custom-llm-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorCustomLlm403ModelAccessDenied,
                "pipeline-error-custom-llm-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorCustomLlm429ExceededQuota,
                "pipeline-error-custom-llm-500-server-error" => ProviderFailedDetailsReason.PipelineErrorCustomLlm500ServerError,
                "pipeline-error-custom-llm-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorCustomLlm503ServerOverloadedError,
                "pipeline-error-custom-llm-llm-failed" => ProviderFailedDetailsReason.PipelineErrorCustomLlmLlmFailed,
                "pipeline-error-custom-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorCustomTranscriberFailed,
                "pipeline-error-custom-voice-failed" => ProviderFailedDetailsReason.PipelineErrorCustomVoiceFailed,
                "pipeline-error-deep-seek-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorDeepSeek400BadRequestValidationFailed,
                "pipeline-error-deep-seek-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorDeepSeek401Unauthorized,
                "pipeline-error-deep-seek-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorDeepSeek403ModelAccessDenied,
                "pipeline-error-deep-seek-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorDeepSeek429ExceededQuota,
                "pipeline-error-deep-seek-500-server-error" => ProviderFailedDetailsReason.PipelineErrorDeepSeek500ServerError,
                "pipeline-error-deep-seek-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorDeepSeek503ServerOverloadedError,
                "pipeline-error-deep-seek-llm-failed" => ProviderFailedDetailsReason.PipelineErrorDeepSeekLlmFailed,
                "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination,
                "pipeline-error-deepgram-returning-401-invalid-credentials" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturning401InvalidCredentials,
                "pipeline-error-deepgram-returning-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturning403ModelAccessDenied,
                "pipeline-error-deepgram-returning-404-not-found" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturning404NotFound,
                "pipeline-error-deepgram-returning-500-invalid-json" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturning500InvalidJson,
                "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach,
                "pipeline-error-deepgram-returning-502-network-error" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502NetworkError,
                "pipeline-error-deepgram-returning-econnreset" => ProviderFailedDetailsReason.PipelineErrorDeepgramReturningEconnreset,
                "pipeline-error-deepgram-transcriber-api-key-missing" => ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberApiKeyMissing,
                "pipeline-error-deepgram-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberFailed,
                "pipeline-error-deepgram-voice-failed" => ProviderFailedDetailsReason.PipelineErrorDeepgramVoiceFailed,
                "pipeline-error-deepinfra-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorDeepinfra400BadRequestValidationFailed,
                "pipeline-error-deepinfra-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorDeepinfra401Unauthorized,
                "pipeline-error-deepinfra-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorDeepinfra403ModelAccessDenied,
                "pipeline-error-deepinfra-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorDeepinfra429ExceededQuota,
                "pipeline-error-deepinfra-500-server-error" => ProviderFailedDetailsReason.PipelineErrorDeepinfra500ServerError,
                "pipeline-error-deepinfra-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorDeepinfra503ServerOverloadedError,
                "pipeline-error-deepinfra-llm-failed" => ProviderFailedDetailsReason.PipelineErrorDeepinfraLlmFailed,
                "pipeline-error-eleven-labs-500-server-error" => ProviderFailedDetailsReason.PipelineErrorElevenLabs500ServerError,
                "pipeline-error-eleven-labs-503-server-error" => ProviderFailedDetailsReason.PipelineErrorElevenLabs503ServerError,
                "pipeline-error-eleven-labs-blocked-account-in-probation" => ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedAccountInProbation,
                "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade" => ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
                "pipeline-error-eleven-labs-blocked-content-against-their-policy" => ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy,
                "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade" => ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade,
                "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade" => ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
                "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification" => ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
                "pipeline-error-eleven-labs-invalid-api-key" => ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidApiKey,
                "pipeline-error-eleven-labs-invalid-voice-samples" => ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidVoiceSamples,
                "pipeline-error-eleven-labs-max-character-limit-exceeded" => ProviderFailedDetailsReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded,
                "pipeline-error-eleven-labs-missing-samples-for-voice-clone" => ProviderFailedDetailsReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone,
                "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus" => ProviderFailedDetailsReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus,
                "pipeline-error-eleven-labs-quota-exceeded" => ProviderFailedDetailsReason.PipelineErrorElevenLabsQuotaExceeded,
                "pipeline-error-eleven-labs-system-busy-and-requested-upgrade" => ProviderFailedDetailsReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade,
                "pipeline-error-eleven-labs-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorElevenLabsTranscriberFailed,
                "pipeline-error-eleven-labs-unauthorized-access" => ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedAccess,
                "pipeline-error-eleven-labs-unauthorized-to-access-model" => ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedToAccessModel,
                "pipeline-error-eleven-labs-unsupported-model" => ProviderFailedDetailsReason.PipelineErrorElevenLabsUnsupportedModel,
                "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner" => ProviderFailedDetailsReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner,
                "pipeline-error-eleven-labs-voice-disabled-by-owner" => ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceDisabledByOwner,
                "pipeline-error-eleven-labs-voice-failed" => ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceFailed,
                "pipeline-error-eleven-labs-voice-not-allowed-for-free-users" => ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers,
                "pipeline-error-eleven-labs-voice-not-fine-tuned" => ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTuned,
                "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used" => ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed,
                "pipeline-error-eleven-labs-voice-not-found" => ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFound,
                "pipeline-error-gladia-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorGladiaTranscriberFailed,
                "pipeline-error-google-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorGoogle400BadRequestValidationFailed,
                "pipeline-error-google-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorGoogle401Unauthorized,
                "pipeline-error-google-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorGoogle403ModelAccessDenied,
                "pipeline-error-google-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorGoogle429ExceededQuota,
                "pipeline-error-google-500-server-error" => ProviderFailedDetailsReason.PipelineErrorGoogle500ServerError,
                "pipeline-error-google-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorGoogle503ServerOverloadedError,
                "pipeline-error-google-llm-failed" => ProviderFailedDetailsReason.PipelineErrorGoogleLlmFailed,
                "pipeline-error-google-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorGoogleTranscriberFailed,
                "pipeline-error-groq-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorGroq400BadRequestValidationFailed,
                "pipeline-error-groq-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorGroq401Unauthorized,
                "pipeline-error-groq-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorGroq403ModelAccessDenied,
                "pipeline-error-groq-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorGroq429ExceededQuota,
                "pipeline-error-groq-500-server-error" => ProviderFailedDetailsReason.PipelineErrorGroq500ServerError,
                "pipeline-error-groq-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorGroq503ServerOverloadedError,
                "pipeline-error-groq-llm-failed" => ProviderFailedDetailsReason.PipelineErrorGroqLlmFailed,
                "pipeline-error-hume-voice-failed" => ProviderFailedDetailsReason.PipelineErrorHumeVoiceFailed,
                "pipeline-error-inflection-ai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorInflectionAi400BadRequestValidationFailed,
                "pipeline-error-inflection-ai-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorInflectionAi401Unauthorized,
                "pipeline-error-inflection-ai-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorInflectionAi403ModelAccessDenied,
                "pipeline-error-inflection-ai-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorInflectionAi429ExceededQuota,
                "pipeline-error-inflection-ai-500-server-error" => ProviderFailedDetailsReason.PipelineErrorInflectionAi500ServerError,
                "pipeline-error-inflection-ai-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorInflectionAi503ServerOverloadedError,
                "pipeline-error-inflection-ai-llm-failed" => ProviderFailedDetailsReason.PipelineErrorInflectionAiLlmFailed,
                "pipeline-error-inworld-voice-failed" => ProviderFailedDetailsReason.PipelineErrorInworldVoiceFailed,
                "pipeline-error-lmnt-voice-failed" => ProviderFailedDetailsReason.PipelineErrorLmntVoiceFailed,
                "pipeline-error-microsoft-voice-failed" => ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceFailed,
                "pipeline-error-microsoft-voice-request-canceled" => ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceRequestCanceled,
                "pipeline-error-minimax-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorMinimax400BadRequestValidationFailed,
                "pipeline-error-minimax-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorMinimax401Unauthorized,
                "pipeline-error-minimax-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorMinimax403ModelAccessDenied,
                "pipeline-error-minimax-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorMinimax429ExceededQuota,
                "pipeline-error-minimax-500-server-error" => ProviderFailedDetailsReason.PipelineErrorMinimax500ServerError,
                "pipeline-error-minimax-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorMinimax503ServerOverloadedError,
                "pipeline-error-minimax-llm-failed" => ProviderFailedDetailsReason.PipelineErrorMinimaxLlmFailed,
                "pipeline-error-minimax-voice-failed" => ProviderFailedDetailsReason.PipelineErrorMinimaxVoiceFailed,
                "pipeline-error-mistral-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorMistral400BadRequestValidationFailed,
                "pipeline-error-mistral-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorMistral401Unauthorized,
                "pipeline-error-mistral-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorMistral403ModelAccessDenied,
                "pipeline-error-mistral-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorMistral429ExceededQuota,
                "pipeline-error-mistral-500-server-error" => ProviderFailedDetailsReason.PipelineErrorMistral500ServerError,
                "pipeline-error-mistral-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorMistral503ServerOverloadedError,
                "pipeline-error-mistral-llm-failed" => ProviderFailedDetailsReason.PipelineErrorMistralLlmFailed,
                "pipeline-error-neuphonic-voice-failed" => ProviderFailedDetailsReason.PipelineErrorNeuphonicVoiceFailed,
                "pipeline-error-openai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorOpenai400BadRequestValidationFailed,
                "pipeline-error-openai-401-account-not-in-organization" => ProviderFailedDetailsReason.PipelineErrorOpenai401AccountNotInOrganization,
                "pipeline-error-openai-401-incorrect-api-key" => ProviderFailedDetailsReason.PipelineErrorOpenai401IncorrectApiKey,
                "pipeline-error-openai-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorOpenai401Unauthorized,
                "pipeline-error-openai-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorOpenai403ModelAccessDenied,
                "pipeline-error-openai-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorOpenai429ExceededQuota,
                "pipeline-error-openai-429-rate-limit-reached" => ProviderFailedDetailsReason.PipelineErrorOpenai429RateLimitReached,
                "pipeline-error-openai-500-server-error" => ProviderFailedDetailsReason.PipelineErrorOpenai500ServerError,
                "pipeline-error-openai-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorOpenai503ServerOverloadedError,
                "pipeline-error-openai-llm-failed" => ProviderFailedDetailsReason.PipelineErrorOpenaiLlmFailed,
                "pipeline-error-openai-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorOpenaiTranscriberFailed,
                "pipeline-error-openai-voice-failed" => ProviderFailedDetailsReason.PipelineErrorOpenaiVoiceFailed,
                "pipeline-error-openrouter-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorOpenrouter400BadRequestValidationFailed,
                "pipeline-error-openrouter-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorOpenrouter401Unauthorized,
                "pipeline-error-openrouter-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorOpenrouter403ModelAccessDenied,
                "pipeline-error-openrouter-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorOpenrouter429ExceededQuota,
                "pipeline-error-openrouter-500-server-error" => ProviderFailedDetailsReason.PipelineErrorOpenrouter500ServerError,
                "pipeline-error-openrouter-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorOpenrouter503ServerOverloadedError,
                "pipeline-error-openrouter-llm-failed" => ProviderFailedDetailsReason.PipelineErrorOpenrouterLlmFailed,
                "pipeline-error-perplexity-ai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorPerplexityAi400BadRequestValidationFailed,
                "pipeline-error-perplexity-ai-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorPerplexityAi401Unauthorized,
                "pipeline-error-perplexity-ai-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorPerplexityAi403ModelAccessDenied,
                "pipeline-error-perplexity-ai-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorPerplexityAi429ExceededQuota,
                "pipeline-error-perplexity-ai-500-server-error" => ProviderFailedDetailsReason.PipelineErrorPerplexityAi500ServerError,
                "pipeline-error-perplexity-ai-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorPerplexityAi503ServerOverloadedError,
                "pipeline-error-perplexity-ai-llm-failed" => ProviderFailedDetailsReason.PipelineErrorPerplexityAiLlmFailed,
                "pipeline-error-playht-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorPlayht401Unauthorized,
                "pipeline-error-playht-403-forbidden-api-access-not-available" => ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable,
                "pipeline-error-playht-403-forbidden-out-of-characters" => ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenOutOfCharacters,
                "pipeline-error-playht-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorPlayht429ExceededQuota,
                "pipeline-error-playht-502-gateway-error" => ProviderFailedDetailsReason.PipelineErrorPlayht502GatewayError,
                "pipeline-error-playht-504-gateway-error" => ProviderFailedDetailsReason.PipelineErrorPlayht504GatewayError,
                "pipeline-error-playht-invalid-emotion" => ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidEmotion,
                "pipeline-error-playht-invalid-voice" => ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidVoice,
                "pipeline-error-playht-out-of-credits" => ProviderFailedDetailsReason.PipelineErrorPlayhtOutOfCredits,
                "pipeline-error-playht-request-timed-out" => ProviderFailedDetailsReason.PipelineErrorPlayhtRequestTimedOut,
                "pipeline-error-playht-unexpected-error" => ProviderFailedDetailsReason.PipelineErrorPlayhtUnexpectedError,
                "pipeline-error-playht-voice-failed" => ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceFailed,
                "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri" => ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri,
                "pipeline-error-reson8-transcriber-auth-failed" => ProviderFailedDetailsReason.PipelineErrorReson8TranscriberAuthFailed,
                "pipeline-error-reson8-transcriber-closed" => ProviderFailedDetailsReason.PipelineErrorReson8TranscriberClosed,
                "pipeline-error-reson8-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorReson8TranscriberFailed,
                "pipeline-error-reson8-transcriber-invalid-config" => ProviderFailedDetailsReason.PipelineErrorReson8TranscriberInvalidConfig,
                "pipeline-error-reson8-transcriber-rate-limited" => ProviderFailedDetailsReason.PipelineErrorReson8TranscriberRateLimited,
                "pipeline-error-rime-ai-llm-failed" => ProviderFailedDetailsReason.PipelineErrorRimeAiLlmFailed,
                "pipeline-error-rime-ai-voice-failed" => ProviderFailedDetailsReason.PipelineErrorRimeAiVoiceFailed,
                "pipeline-error-runpod-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorRunpod400BadRequestValidationFailed,
                "pipeline-error-runpod-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorRunpod401Unauthorized,
                "pipeline-error-runpod-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorRunpod403ModelAccessDenied,
                "pipeline-error-runpod-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorRunpod429ExceededQuota,
                "pipeline-error-runpod-500-server-error" => ProviderFailedDetailsReason.PipelineErrorRunpod500ServerError,
                "pipeline-error-runpod-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorRunpod503ServerOverloadedError,
                "pipeline-error-runpod-llm-failed" => ProviderFailedDetailsReason.PipelineErrorRunpodLlmFailed,
                "pipeline-error-sesame-voice-failed" => ProviderFailedDetailsReason.PipelineErrorSesameVoiceFailed,
                "pipeline-error-smallest-ai-voice-failed" => ProviderFailedDetailsReason.PipelineErrorSmallestAiVoiceFailed,
                "pipeline-error-soniox-transcriber-auth-failed" => ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberAuthFailed,
                "pipeline-error-soniox-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberFailed,
                "pipeline-error-soniox-transcriber-invalid-config" => ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberInvalidConfig,
                "pipeline-error-soniox-transcriber-rate-limited" => ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberRateLimited,
                "pipeline-error-soniox-transcriber-server-error" => ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberServerError,
                "pipeline-error-speechmatics-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorSpeechmaticsTranscriberFailed,
                "pipeline-error-talkscriber-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorTalkscriberTranscriberFailed,
                "pipeline-error-tavus-video-failed" => ProviderFailedDetailsReason.PipelineErrorTavusVideoFailed,
                "pipeline-error-together-ai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorTogetherAi400BadRequestValidationFailed,
                "pipeline-error-together-ai-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorTogetherAi401Unauthorized,
                "pipeline-error-together-ai-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorTogetherAi403ModelAccessDenied,
                "pipeline-error-together-ai-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorTogetherAi429ExceededQuota,
                "pipeline-error-together-ai-500-server-error" => ProviderFailedDetailsReason.PipelineErrorTogetherAi500ServerError,
                "pipeline-error-together-ai-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorTogetherAi503ServerOverloadedError,
                "pipeline-error-together-ai-llm-failed" => ProviderFailedDetailsReason.PipelineErrorTogetherAiLlmFailed,
                "pipeline-error-vapi-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorVapi400BadRequestValidationFailed,
                "pipeline-error-vapi-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorVapi401Unauthorized,
                "pipeline-error-vapi-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorVapi403ModelAccessDenied,
                "pipeline-error-vapi-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorVapi429ExceededQuota,
                "pipeline-error-vapi-500-server-error" => ProviderFailedDetailsReason.PipelineErrorVapi500ServerError,
                "pipeline-error-vapi-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorVapi503ServerOverloadedError,
                "pipeline-error-vapi-llm-failed" => ProviderFailedDetailsReason.PipelineErrorVapiLlmFailed,
                "pipeline-error-vapi-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorVapiTranscriberFailed,
                "pipeline-error-vapi-voice-failed" => ProviderFailedDetailsReason.PipelineErrorVapiVoiceFailed,
                "pipeline-error-wellsaid-voice-failed" => ProviderFailedDetailsReason.PipelineErrorWellsaidVoiceFailed,
                "pipeline-error-xai-400-bad-request-validation-failed" => ProviderFailedDetailsReason.PipelineErrorXai400BadRequestValidationFailed,
                "pipeline-error-xai-401-unauthorized" => ProviderFailedDetailsReason.PipelineErrorXai401Unauthorized,
                "pipeline-error-xai-403-model-access-denied" => ProviderFailedDetailsReason.PipelineErrorXai403ModelAccessDenied,
                "pipeline-error-xai-429-exceeded-quota" => ProviderFailedDetailsReason.PipelineErrorXai429ExceededQuota,
                "pipeline-error-xai-500-server-error" => ProviderFailedDetailsReason.PipelineErrorXai500ServerError,
                "pipeline-error-xai-503-server-overloaded-error" => ProviderFailedDetailsReason.PipelineErrorXai503ServerOverloadedError,
                "pipeline-error-xai-llm-failed" => ProviderFailedDetailsReason.PipelineErrorXaiLlmFailed,
                "pipeline-error-xai-transcriber-auth-failed" => ProviderFailedDetailsReason.PipelineErrorXaiTranscriberAuthFailed,
                "pipeline-error-xai-transcriber-failed" => ProviderFailedDetailsReason.PipelineErrorXaiTranscriberFailed,
                "pipeline-error-xai-transcriber-invalid-config" => ProviderFailedDetailsReason.PipelineErrorXaiTranscriberInvalidConfig,
                "pipeline-error-xai-transcriber-rate-limited" => ProviderFailedDetailsReason.PipelineErrorXaiTranscriberRateLimited,
                "pipeline-error-xai-transcriber-server-error" => ProviderFailedDetailsReason.PipelineErrorXaiTranscriberServerError,
                "pipeline-error-xai-voice-failed" => ProviderFailedDetailsReason.PipelineErrorXaiVoiceFailed,
                "scheduled-call-deleted" => ProviderFailedDetailsReason.ScheduledCallDeleted,
                "silence-timed-out" => ProviderFailedDetailsReason.SilenceTimedOut,
                "sip-outbound-carrier-released-call" => ProviderFailedDetailsReason.SipOutboundCarrierReleasedCall,
                "sip-outbound-unallocated-number" => ProviderFailedDetailsReason.SipOutboundUnallocatedNumber,
                "twilio-failed-to-connect-call" => ProviderFailedDetailsReason.TwilioFailedToConnectCall,
                "twilio-reported-customer-misdialed" => ProviderFailedDetailsReason.TwilioReportedCustomerMisdialed,
                "voicemail" => ProviderFailedDetailsReason.Voicemail,
                "vonage-completed" => ProviderFailedDetailsReason.VonageCompleted,
                "vonage-disconnected" => ProviderFailedDetailsReason.VonageDisconnected,
                "vonage-failed-to-connect-call" => ProviderFailedDetailsReason.VonageFailedToConnectCall,
                "vonage-rejected" => ProviderFailedDetailsReason.VonageRejected,
                "worker-shutdown" => ProviderFailedDetailsReason.WorkerShutdown,
                _ => null,
            };
        }
    }
}