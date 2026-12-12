
#nullable enable

namespace Vapi
{
    /// <summary>
    /// This is the OpenAI model that will be used.<br/>
    /// For GPT-Live configuration and supported settings, see https://docs.vapi.ai/gpt-live/overview.<br/>
    /// When using Vapi OpenAI or your own Azure Credentials, you have the option to specify the region for the selected model. This shouldn't be specified unless you have a specific reason to do so. Vapi will automatically find the fastest region that make sense.<br/>
    /// This is helpful when you are required to comply with Data Residency rules. Learn more about Azure regions here https://azure.microsoft.com/en-us/explore/global-infrastructure/data-residency/.<br/>
    /// @default undefined
    /// </summary>
    public enum OpenAIModelModel
    {
        /// <summary>
        ///
        /// </summary>
        ChatLatest,
        /// <summary>
        ///
        /// </summary>
        Chatgpt4oLatest,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo0125,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo0125_canadaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo0125_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo0125_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo0613,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo1106,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo1106_canadaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo1106_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt35Turbo16k,
        /// <summary>
        ///
        /// </summary>
        Gpt4,
        /// <summary>
        ///
        /// </summary>
        Gpt40125Preview,
        /// <summary>
        ///
        /// </summary>
        Gpt40125Preview_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt40125Preview_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt40125Preview_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt40613,
        /// <summary>
        ///
        /// </summary>
        Gpt40613_canadaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_australiaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_canadaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_france,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_india,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_norway,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_uk,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt41106Preview_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt4Turbo,
        /// <summary>
        ///
        /// </summary>
        Gpt4Turbo20240409,
        /// <summary>
        ///
        /// </summary>
        Gpt4Turbo20240409_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt4TurboPreview,
        /// <summary>
        ///
        /// </summary>
        Gpt41,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_germanywestcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_polandcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_spaincentral,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_westeurope,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt4120250414_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_germanywestcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_polandcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_spaincentral,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_westeurope,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini20250414_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano20250414,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano20250414_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano20250414_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano20250414_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano20250414_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt41Nano20250414_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt41_australiaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt4o,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240513,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240513_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240513_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240513_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240513_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240513_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240513_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240806,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240806_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240806_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240806_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240806_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240806_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20240806_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_germanywestcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_polandcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_spaincentral,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_westeurope,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt4o20241120_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini20240718,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini20240718_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini20240718_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini20240718_northcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini20240718_southcentralus,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini20240718_westus,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMini20240718_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMiniRealtimePreview20241217,
        /// <summary>
        ///
        /// </summary>
        Gpt4oRealtimePreview20241001,
        /// <summary>
        ///
        /// </summary>
        Gpt4oRealtimePreview20241217,
        /// <summary>
        ///
        /// </summary>
        Gpt4o_australiaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt5,
        /// <summary>
        ///
        /// </summary>
        Gpt5ChatLatest,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini_germanywestcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini_polandcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini_spaincentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini_westeurope,
        /// <summary>
        ///
        /// </summary>
        Gpt5Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt5Nano_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt5Nano_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt51,
        /// <summary>
        ///
        /// </summary>
        Gpt51ChatLatest,
        /// <summary>
        ///
        /// </summary>
        Gpt51_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt51_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt52,
        /// <summary>
        ///
        /// </summary>
        Gpt52ChatLatest,
        /// <summary>
        ///
        /// </summary>
        Gpt52_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt52_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt54,
        /// <summary>
        ///
        /// </summary>
        Gpt54Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt54Mini_australiaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt54Mini_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt54Mini_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt54Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt54Nano_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt54Nano_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt54_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt54_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt55,
        /// <summary>
        ///
        /// </summary>
        Gpt56Luna,
        /// <summary>
        ///
        /// </summary>
        Gpt56Luna_australiaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt56Luna_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt56Sol,
        /// <summary>
        ///
        /// </summary>
        Gpt56Sol_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt56Terra,
        /// <summary>
        ///
        /// </summary>
        Gpt56Terra_westus3,
        /// <summary>
        ///
        /// </summary>
        Gpt5_canadaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt5_eastus,
        /// <summary>
        ///
        /// </summary>
        Gpt5_eastus2,
        /// <summary>
        ///
        /// </summary>
        Gpt5_germanywestcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5_polandcentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5_spaincentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5_swedencentral,
        /// <summary>
        ///
        /// </summary>
        Gpt5_westeurope,
        /// <summary>
        ///
        /// </summary>
        Gpt6Luna,
        /// <summary>
        ///
        /// </summary>
        Gpt6Luna_australiaeast,
        /// <summary>
        ///
        /// </summary>
        Gpt61Terra,
        /// <summary>
        ///
        /// </summary>
        GptLive1,
        /// <summary>
        ///
        /// </summary>
        GptLive11,
        /// <summary>
        ///
        /// </summary>
        GptRealtime2,
        /// <summary>
        ///
        /// </summary>
        GptRealtime20250828,
        /// <summary>
        ///
        /// </summary>
        GptRealtimeMini20251215,
        /// <summary>
        ///
        /// </summary>
        O1Mini,
        /// <summary>
        ///
        /// </summary>
        O1Mini20240912,
        /// <summary>
        ///
        /// </summary>
        O3,
        /// <summary>
        ///
        /// </summary>
        O3Mini,
        /// <summary>
        ///
        /// </summary>
        O4Mini,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenAIModelModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenAIModelModel value)
        {
            return value switch
            {
                OpenAIModelModel.ChatLatest => "chat-latest",
                OpenAIModelModel.Chatgpt4oLatest => "chatgpt-4o-latest",
                OpenAIModelModel.Gpt35Turbo => "gpt-3.5-turbo",
                OpenAIModelModel.Gpt35Turbo0125 => "gpt-3.5-turbo-0125",
                OpenAIModelModel.Gpt35Turbo0125_canadaeast => "gpt-3.5-turbo-0125:canadaeast",
                OpenAIModelModel.Gpt35Turbo0125_northcentralus => "gpt-3.5-turbo-0125:northcentralus",
                OpenAIModelModel.Gpt35Turbo0125_southcentralus => "gpt-3.5-turbo-0125:southcentralus",
                OpenAIModelModel.Gpt35Turbo0613 => "gpt-3.5-turbo-0613",
                OpenAIModelModel.Gpt35Turbo1106 => "gpt-3.5-turbo-1106",
                OpenAIModelModel.Gpt35Turbo1106_canadaeast => "gpt-3.5-turbo-1106:canadaeast",
                OpenAIModelModel.Gpt35Turbo1106_westus => "gpt-3.5-turbo-1106:westus",
                OpenAIModelModel.Gpt35Turbo16k => "gpt-3.5-turbo-16k",
                OpenAIModelModel.Gpt4 => "gpt-4",
                OpenAIModelModel.Gpt40125Preview => "gpt-4-0125-preview",
                OpenAIModelModel.Gpt40125Preview_eastus => "gpt-4-0125-preview:eastus",
                OpenAIModelModel.Gpt40125Preview_northcentralus => "gpt-4-0125-preview:northcentralus",
                OpenAIModelModel.Gpt40125Preview_southcentralus => "gpt-4-0125-preview:southcentralus",
                OpenAIModelModel.Gpt40613 => "gpt-4-0613",
                OpenAIModelModel.Gpt40613_canadaeast => "gpt-4-0613:canadaeast",
                OpenAIModelModel.Gpt41106Preview => "gpt-4-1106-preview",
                OpenAIModelModel.Gpt41106Preview_australiaeast => "gpt-4-1106-preview:australiaeast",
                OpenAIModelModel.Gpt41106Preview_canadaeast => "gpt-4-1106-preview:canadaeast",
                OpenAIModelModel.Gpt41106Preview_france => "gpt-4-1106-preview:france",
                OpenAIModelModel.Gpt41106Preview_india => "gpt-4-1106-preview:india",
                OpenAIModelModel.Gpt41106Preview_norway => "gpt-4-1106-preview:norway",
                OpenAIModelModel.Gpt41106Preview_swedencentral => "gpt-4-1106-preview:swedencentral",
                OpenAIModelModel.Gpt41106Preview_uk => "gpt-4-1106-preview:uk",
                OpenAIModelModel.Gpt41106Preview_westus => "gpt-4-1106-preview:westus",
                OpenAIModelModel.Gpt41106Preview_westus3 => "gpt-4-1106-preview:westus3",
                OpenAIModelModel.Gpt4Turbo => "gpt-4-turbo",
                OpenAIModelModel.Gpt4Turbo20240409 => "gpt-4-turbo-2024-04-09",
                OpenAIModelModel.Gpt4Turbo20240409_eastus2 => "gpt-4-turbo-2024-04-09:eastus2",
                OpenAIModelModel.Gpt4TurboPreview => "gpt-4-turbo-preview",
                OpenAIModelModel.Gpt41 => "gpt-4.1",
                OpenAIModelModel.Gpt4120250414 => "gpt-4.1-2025-04-14",
                OpenAIModelModel.Gpt4120250414_eastus => "gpt-4.1-2025-04-14:eastus",
                OpenAIModelModel.Gpt4120250414_eastus2 => "gpt-4.1-2025-04-14:eastus2",
                OpenAIModelModel.Gpt4120250414_germanywestcentral => "gpt-4.1-2025-04-14:germanywestcentral",
                OpenAIModelModel.Gpt4120250414_northcentralus => "gpt-4.1-2025-04-14:northcentralus",
                OpenAIModelModel.Gpt4120250414_polandcentral => "gpt-4.1-2025-04-14:polandcentral",
                OpenAIModelModel.Gpt4120250414_southcentralus => "gpt-4.1-2025-04-14:southcentralus",
                OpenAIModelModel.Gpt4120250414_spaincentral => "gpt-4.1-2025-04-14:spaincentral",
                OpenAIModelModel.Gpt4120250414_westeurope => "gpt-4.1-2025-04-14:westeurope",
                OpenAIModelModel.Gpt4120250414_westus => "gpt-4.1-2025-04-14:westus",
                OpenAIModelModel.Gpt4120250414_westus3 => "gpt-4.1-2025-04-14:westus3",
                OpenAIModelModel.Gpt41Mini => "gpt-4.1-mini",
                OpenAIModelModel.Gpt41Mini20250414 => "gpt-4.1-mini-2025-04-14",
                OpenAIModelModel.Gpt41Mini20250414_eastus => "gpt-4.1-mini-2025-04-14:eastus",
                OpenAIModelModel.Gpt41Mini20250414_eastus2 => "gpt-4.1-mini-2025-04-14:eastus2",
                OpenAIModelModel.Gpt41Mini20250414_germanywestcentral => "gpt-4.1-mini-2025-04-14:germanywestcentral",
                OpenAIModelModel.Gpt41Mini20250414_northcentralus => "gpt-4.1-mini-2025-04-14:northcentralus",
                OpenAIModelModel.Gpt41Mini20250414_polandcentral => "gpt-4.1-mini-2025-04-14:polandcentral",
                OpenAIModelModel.Gpt41Mini20250414_southcentralus => "gpt-4.1-mini-2025-04-14:southcentralus",
                OpenAIModelModel.Gpt41Mini20250414_spaincentral => "gpt-4.1-mini-2025-04-14:spaincentral",
                OpenAIModelModel.Gpt41Mini20250414_westeurope => "gpt-4.1-mini-2025-04-14:westeurope",
                OpenAIModelModel.Gpt41Mini20250414_westus => "gpt-4.1-mini-2025-04-14:westus",
                OpenAIModelModel.Gpt41Mini20250414_westus3 => "gpt-4.1-mini-2025-04-14:westus3",
                OpenAIModelModel.Gpt41Nano => "gpt-4.1-nano",
                OpenAIModelModel.Gpt41Nano20250414 => "gpt-4.1-nano-2025-04-14",
                OpenAIModelModel.Gpt41Nano20250414_eastus2 => "gpt-4.1-nano-2025-04-14:eastus2",
                OpenAIModelModel.Gpt41Nano20250414_northcentralus => "gpt-4.1-nano-2025-04-14:northcentralus",
                OpenAIModelModel.Gpt41Nano20250414_southcentralus => "gpt-4.1-nano-2025-04-14:southcentralus",
                OpenAIModelModel.Gpt41Nano20250414_westus => "gpt-4.1-nano-2025-04-14:westus",
                OpenAIModelModel.Gpt41Nano20250414_westus3 => "gpt-4.1-nano-2025-04-14:westus3",
                OpenAIModelModel.Gpt41_australiaeast => "gpt-4.1:australiaeast",
                OpenAIModelModel.Gpt4o => "gpt-4o",
                OpenAIModelModel.Gpt4o20240513 => "gpt-4o-2024-05-13",
                OpenAIModelModel.Gpt4o20240513_eastus => "gpt-4o-2024-05-13:eastus",
                OpenAIModelModel.Gpt4o20240513_eastus2 => "gpt-4o-2024-05-13:eastus2",
                OpenAIModelModel.Gpt4o20240513_northcentralus => "gpt-4o-2024-05-13:northcentralus",
                OpenAIModelModel.Gpt4o20240513_southcentralus => "gpt-4o-2024-05-13:southcentralus",
                OpenAIModelModel.Gpt4o20240513_westus => "gpt-4o-2024-05-13:westus",
                OpenAIModelModel.Gpt4o20240513_westus3 => "gpt-4o-2024-05-13:westus3",
                OpenAIModelModel.Gpt4o20240806 => "gpt-4o-2024-08-06",
                OpenAIModelModel.Gpt4o20240806_eastus => "gpt-4o-2024-08-06:eastus",
                OpenAIModelModel.Gpt4o20240806_eastus2 => "gpt-4o-2024-08-06:eastus2",
                OpenAIModelModel.Gpt4o20240806_northcentralus => "gpt-4o-2024-08-06:northcentralus",
                OpenAIModelModel.Gpt4o20240806_southcentralus => "gpt-4o-2024-08-06:southcentralus",
                OpenAIModelModel.Gpt4o20240806_westus => "gpt-4o-2024-08-06:westus",
                OpenAIModelModel.Gpt4o20240806_westus3 => "gpt-4o-2024-08-06:westus3",
                OpenAIModelModel.Gpt4o20241120 => "gpt-4o-2024-11-20",
                OpenAIModelModel.Gpt4o20241120_eastus => "gpt-4o-2024-11-20:eastus",
                OpenAIModelModel.Gpt4o20241120_eastus2 => "gpt-4o-2024-11-20:eastus2",
                OpenAIModelModel.Gpt4o20241120_germanywestcentral => "gpt-4o-2024-11-20:germanywestcentral",
                OpenAIModelModel.Gpt4o20241120_polandcentral => "gpt-4o-2024-11-20:polandcentral",
                OpenAIModelModel.Gpt4o20241120_southcentralus => "gpt-4o-2024-11-20:southcentralus",
                OpenAIModelModel.Gpt4o20241120_spaincentral => "gpt-4o-2024-11-20:spaincentral",
                OpenAIModelModel.Gpt4o20241120_swedencentral => "gpt-4o-2024-11-20:swedencentral",
                OpenAIModelModel.Gpt4o20241120_westeurope => "gpt-4o-2024-11-20:westeurope",
                OpenAIModelModel.Gpt4o20241120_westus => "gpt-4o-2024-11-20:westus",
                OpenAIModelModel.Gpt4o20241120_westus3 => "gpt-4o-2024-11-20:westus3",
                OpenAIModelModel.Gpt4oMini => "gpt-4o-mini",
                OpenAIModelModel.Gpt4oMini20240718 => "gpt-4o-mini-2024-07-18",
                OpenAIModelModel.Gpt4oMini20240718_eastus => "gpt-4o-mini-2024-07-18:eastus",
                OpenAIModelModel.Gpt4oMini20240718_eastus2 => "gpt-4o-mini-2024-07-18:eastus2",
                OpenAIModelModel.Gpt4oMini20240718_northcentralus => "gpt-4o-mini-2024-07-18:northcentralus",
                OpenAIModelModel.Gpt4oMini20240718_southcentralus => "gpt-4o-mini-2024-07-18:southcentralus",
                OpenAIModelModel.Gpt4oMini20240718_westus => "gpt-4o-mini-2024-07-18:westus",
                OpenAIModelModel.Gpt4oMini20240718_westus3 => "gpt-4o-mini-2024-07-18:westus3",
                OpenAIModelModel.Gpt4oMiniRealtimePreview20241217 => "gpt-4o-mini-realtime-preview-2024-12-17",
                OpenAIModelModel.Gpt4oRealtimePreview20241001 => "gpt-4o-realtime-preview-2024-10-01",
                OpenAIModelModel.Gpt4oRealtimePreview20241217 => "gpt-4o-realtime-preview-2024-12-17",
                OpenAIModelModel.Gpt4o_australiaeast => "gpt-4o:australiaeast",
                OpenAIModelModel.Gpt5 => "gpt-5",
                OpenAIModelModel.Gpt5ChatLatest => "gpt-5-chat-latest",
                OpenAIModelModel.Gpt5Mini => "gpt-5-mini",
                OpenAIModelModel.Gpt5Mini_eastus2 => "gpt-5-mini:eastus2",
                OpenAIModelModel.Gpt5Mini_germanywestcentral => "gpt-5-mini:germanywestcentral",
                OpenAIModelModel.Gpt5Mini_polandcentral => "gpt-5-mini:polandcentral",
                OpenAIModelModel.Gpt5Mini_spaincentral => "gpt-5-mini:spaincentral",
                OpenAIModelModel.Gpt5Mini_swedencentral => "gpt-5-mini:swedencentral",
                OpenAIModelModel.Gpt5Mini_westeurope => "gpt-5-mini:westeurope",
                OpenAIModelModel.Gpt5Nano => "gpt-5-nano",
                OpenAIModelModel.Gpt5Nano_eastus2 => "gpt-5-nano:eastus2",
                OpenAIModelModel.Gpt5Nano_swedencentral => "gpt-5-nano:swedencentral",
                OpenAIModelModel.Gpt51 => "gpt-5.1",
                OpenAIModelModel.Gpt51ChatLatest => "gpt-5.1-chat-latest",
                OpenAIModelModel.Gpt51_eastus2 => "gpt-5.1:eastus2",
                OpenAIModelModel.Gpt51_swedencentral => "gpt-5.1:swedencentral",
                OpenAIModelModel.Gpt52 => "gpt-5.2",
                OpenAIModelModel.Gpt52ChatLatest => "gpt-5.2-chat-latest",
                OpenAIModelModel.Gpt52_eastus2 => "gpt-5.2:eastus2",
                OpenAIModelModel.Gpt52_swedencentral => "gpt-5.2:swedencentral",
                OpenAIModelModel.Gpt54 => "gpt-5.4",
                OpenAIModelModel.Gpt54Mini => "gpt-5.4-mini",
                OpenAIModelModel.Gpt54Mini_australiaeast => "gpt-5.4-mini:australiaeast",
                OpenAIModelModel.Gpt54Mini_eastus2 => "gpt-5.4-mini:eastus2",
                OpenAIModelModel.Gpt54Mini_swedencentral => "gpt-5.4-mini:swedencentral",
                OpenAIModelModel.Gpt54Nano => "gpt-5.4-nano",
                OpenAIModelModel.Gpt54Nano_eastus2 => "gpt-5.4-nano:eastus2",
                OpenAIModelModel.Gpt54Nano_swedencentral => "gpt-5.4-nano:swedencentral",
                OpenAIModelModel.Gpt54_eastus2 => "gpt-5.4:eastus2",
                OpenAIModelModel.Gpt54_swedencentral => "gpt-5.4:swedencentral",
                OpenAIModelModel.Gpt55 => "gpt-5.5",
                OpenAIModelModel.Gpt56Luna => "gpt-5.6-luna",
                OpenAIModelModel.Gpt56Luna_australiaeast => "gpt-5.6-luna:australiaeast",
                OpenAIModelModel.Gpt56Luna_westus3 => "gpt-5.6-luna:westus3",
                OpenAIModelModel.Gpt56Sol => "gpt-5.6-sol",
                OpenAIModelModel.Gpt56Sol_westus3 => "gpt-5.6-sol:westus3",
                OpenAIModelModel.Gpt56Terra => "gpt-5.6-terra",
                OpenAIModelModel.Gpt56Terra_westus3 => "gpt-5.6-terra:westus3",
                OpenAIModelModel.Gpt5_canadaeast => "gpt-5:canadaeast",
                OpenAIModelModel.Gpt5_eastus => "gpt-5:eastus",
                OpenAIModelModel.Gpt5_eastus2 => "gpt-5:eastus2",
                OpenAIModelModel.Gpt5_germanywestcentral => "gpt-5:germanywestcentral",
                OpenAIModelModel.Gpt5_polandcentral => "gpt-5:polandcentral",
                OpenAIModelModel.Gpt5_spaincentral => "gpt-5:spaincentral",
                OpenAIModelModel.Gpt5_swedencentral => "gpt-5:swedencentral",
                OpenAIModelModel.Gpt5_westeurope => "gpt-5:westeurope",
                OpenAIModelModel.Gpt6Luna => "gpt-6-luna",
                OpenAIModelModel.Gpt6Luna_australiaeast => "gpt-6-luna:australiaeast",
                OpenAIModelModel.Gpt61Terra => "gpt-6.1-terra",
                OpenAIModelModel.GptLive1 => "gpt-live-1",
                OpenAIModelModel.GptLive11 => "gpt-live-1.1",
                OpenAIModelModel.GptRealtime2 => "gpt-realtime-2",
                OpenAIModelModel.GptRealtime20250828 => "gpt-realtime-2025-08-28",
                OpenAIModelModel.GptRealtimeMini20251215 => "gpt-realtime-mini-2025-12-15",
                OpenAIModelModel.O1Mini => "o1-mini",
                OpenAIModelModel.O1Mini20240912 => "o1-mini-2024-09-12",
                OpenAIModelModel.O3 => "o3",
                OpenAIModelModel.O3Mini => "o3-mini",
                OpenAIModelModel.O4Mini => "o4-mini",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenAIModelModel? ToEnum(string value)
        {
            return value switch
            {
                "chat-latest" => OpenAIModelModel.ChatLatest,
                "chatgpt-4o-latest" => OpenAIModelModel.Chatgpt4oLatest,
                "gpt-3.5-turbo" => OpenAIModelModel.Gpt35Turbo,
                "gpt-3.5-turbo-0125" => OpenAIModelModel.Gpt35Turbo0125,
                "gpt-3.5-turbo-0125:canadaeast" => OpenAIModelModel.Gpt35Turbo0125_canadaeast,
                "gpt-3.5-turbo-0125:northcentralus" => OpenAIModelModel.Gpt35Turbo0125_northcentralus,
                "gpt-3.5-turbo-0125:southcentralus" => OpenAIModelModel.Gpt35Turbo0125_southcentralus,
                "gpt-3.5-turbo-0613" => OpenAIModelModel.Gpt35Turbo0613,
                "gpt-3.5-turbo-1106" => OpenAIModelModel.Gpt35Turbo1106,
                "gpt-3.5-turbo-1106:canadaeast" => OpenAIModelModel.Gpt35Turbo1106_canadaeast,
                "gpt-3.5-turbo-1106:westus" => OpenAIModelModel.Gpt35Turbo1106_westus,
                "gpt-3.5-turbo-16k" => OpenAIModelModel.Gpt35Turbo16k,
                "gpt-4" => OpenAIModelModel.Gpt4,
                "gpt-4-0125-preview" => OpenAIModelModel.Gpt40125Preview,
                "gpt-4-0125-preview:eastus" => OpenAIModelModel.Gpt40125Preview_eastus,
                "gpt-4-0125-preview:northcentralus" => OpenAIModelModel.Gpt40125Preview_northcentralus,
                "gpt-4-0125-preview:southcentralus" => OpenAIModelModel.Gpt40125Preview_southcentralus,
                "gpt-4-0613" => OpenAIModelModel.Gpt40613,
                "gpt-4-0613:canadaeast" => OpenAIModelModel.Gpt40613_canadaeast,
                "gpt-4-1106-preview" => OpenAIModelModel.Gpt41106Preview,
                "gpt-4-1106-preview:australiaeast" => OpenAIModelModel.Gpt41106Preview_australiaeast,
                "gpt-4-1106-preview:canadaeast" => OpenAIModelModel.Gpt41106Preview_canadaeast,
                "gpt-4-1106-preview:france" => OpenAIModelModel.Gpt41106Preview_france,
                "gpt-4-1106-preview:india" => OpenAIModelModel.Gpt41106Preview_india,
                "gpt-4-1106-preview:norway" => OpenAIModelModel.Gpt41106Preview_norway,
                "gpt-4-1106-preview:swedencentral" => OpenAIModelModel.Gpt41106Preview_swedencentral,
                "gpt-4-1106-preview:uk" => OpenAIModelModel.Gpt41106Preview_uk,
                "gpt-4-1106-preview:westus" => OpenAIModelModel.Gpt41106Preview_westus,
                "gpt-4-1106-preview:westus3" => OpenAIModelModel.Gpt41106Preview_westus3,
                "gpt-4-turbo" => OpenAIModelModel.Gpt4Turbo,
                "gpt-4-turbo-2024-04-09" => OpenAIModelModel.Gpt4Turbo20240409,
                "gpt-4-turbo-2024-04-09:eastus2" => OpenAIModelModel.Gpt4Turbo20240409_eastus2,
                "gpt-4-turbo-preview" => OpenAIModelModel.Gpt4TurboPreview,
                "gpt-4.1" => OpenAIModelModel.Gpt41,
                "gpt-4.1-2025-04-14" => OpenAIModelModel.Gpt4120250414,
                "gpt-4.1-2025-04-14:eastus" => OpenAIModelModel.Gpt4120250414_eastus,
                "gpt-4.1-2025-04-14:eastus2" => OpenAIModelModel.Gpt4120250414_eastus2,
                "gpt-4.1-2025-04-14:germanywestcentral" => OpenAIModelModel.Gpt4120250414_germanywestcentral,
                "gpt-4.1-2025-04-14:northcentralus" => OpenAIModelModel.Gpt4120250414_northcentralus,
                "gpt-4.1-2025-04-14:polandcentral" => OpenAIModelModel.Gpt4120250414_polandcentral,
                "gpt-4.1-2025-04-14:southcentralus" => OpenAIModelModel.Gpt4120250414_southcentralus,
                "gpt-4.1-2025-04-14:spaincentral" => OpenAIModelModel.Gpt4120250414_spaincentral,
                "gpt-4.1-2025-04-14:westeurope" => OpenAIModelModel.Gpt4120250414_westeurope,
                "gpt-4.1-2025-04-14:westus" => OpenAIModelModel.Gpt4120250414_westus,
                "gpt-4.1-2025-04-14:westus3" => OpenAIModelModel.Gpt4120250414_westus3,
                "gpt-4.1-mini" => OpenAIModelModel.Gpt41Mini,
                "gpt-4.1-mini-2025-04-14" => OpenAIModelModel.Gpt41Mini20250414,
                "gpt-4.1-mini-2025-04-14:eastus" => OpenAIModelModel.Gpt41Mini20250414_eastus,
                "gpt-4.1-mini-2025-04-14:eastus2" => OpenAIModelModel.Gpt41Mini20250414_eastus2,
                "gpt-4.1-mini-2025-04-14:germanywestcentral" => OpenAIModelModel.Gpt41Mini20250414_germanywestcentral,
                "gpt-4.1-mini-2025-04-14:northcentralus" => OpenAIModelModel.Gpt41Mini20250414_northcentralus,
                "gpt-4.1-mini-2025-04-14:polandcentral" => OpenAIModelModel.Gpt41Mini20250414_polandcentral,
                "gpt-4.1-mini-2025-04-14:southcentralus" => OpenAIModelModel.Gpt41Mini20250414_southcentralus,
                "gpt-4.1-mini-2025-04-14:spaincentral" => OpenAIModelModel.Gpt41Mini20250414_spaincentral,
                "gpt-4.1-mini-2025-04-14:westeurope" => OpenAIModelModel.Gpt41Mini20250414_westeurope,
                "gpt-4.1-mini-2025-04-14:westus" => OpenAIModelModel.Gpt41Mini20250414_westus,
                "gpt-4.1-mini-2025-04-14:westus3" => OpenAIModelModel.Gpt41Mini20250414_westus3,
                "gpt-4.1-nano" => OpenAIModelModel.Gpt41Nano,
                "gpt-4.1-nano-2025-04-14" => OpenAIModelModel.Gpt41Nano20250414,
                "gpt-4.1-nano-2025-04-14:eastus2" => OpenAIModelModel.Gpt41Nano20250414_eastus2,
                "gpt-4.1-nano-2025-04-14:northcentralus" => OpenAIModelModel.Gpt41Nano20250414_northcentralus,
                "gpt-4.1-nano-2025-04-14:southcentralus" => OpenAIModelModel.Gpt41Nano20250414_southcentralus,
                "gpt-4.1-nano-2025-04-14:westus" => OpenAIModelModel.Gpt41Nano20250414_westus,
                "gpt-4.1-nano-2025-04-14:westus3" => OpenAIModelModel.Gpt41Nano20250414_westus3,
                "gpt-4.1:australiaeast" => OpenAIModelModel.Gpt41_australiaeast,
                "gpt-4o" => OpenAIModelModel.Gpt4o,
                "gpt-4o-2024-05-13" => OpenAIModelModel.Gpt4o20240513,
                "gpt-4o-2024-05-13:eastus" => OpenAIModelModel.Gpt4o20240513_eastus,
                "gpt-4o-2024-05-13:eastus2" => OpenAIModelModel.Gpt4o20240513_eastus2,
                "gpt-4o-2024-05-13:northcentralus" => OpenAIModelModel.Gpt4o20240513_northcentralus,
                "gpt-4o-2024-05-13:southcentralus" => OpenAIModelModel.Gpt4o20240513_southcentralus,
                "gpt-4o-2024-05-13:westus" => OpenAIModelModel.Gpt4o20240513_westus,
                "gpt-4o-2024-05-13:westus3" => OpenAIModelModel.Gpt4o20240513_westus3,
                "gpt-4o-2024-08-06" => OpenAIModelModel.Gpt4o20240806,
                "gpt-4o-2024-08-06:eastus" => OpenAIModelModel.Gpt4o20240806_eastus,
                "gpt-4o-2024-08-06:eastus2" => OpenAIModelModel.Gpt4o20240806_eastus2,
                "gpt-4o-2024-08-06:northcentralus" => OpenAIModelModel.Gpt4o20240806_northcentralus,
                "gpt-4o-2024-08-06:southcentralus" => OpenAIModelModel.Gpt4o20240806_southcentralus,
                "gpt-4o-2024-08-06:westus" => OpenAIModelModel.Gpt4o20240806_westus,
                "gpt-4o-2024-08-06:westus3" => OpenAIModelModel.Gpt4o20240806_westus3,
                "gpt-4o-2024-11-20" => OpenAIModelModel.Gpt4o20241120,
                "gpt-4o-2024-11-20:eastus" => OpenAIModelModel.Gpt4o20241120_eastus,
                "gpt-4o-2024-11-20:eastus2" => OpenAIModelModel.Gpt4o20241120_eastus2,
                "gpt-4o-2024-11-20:germanywestcentral" => OpenAIModelModel.Gpt4o20241120_germanywestcentral,
                "gpt-4o-2024-11-20:polandcentral" => OpenAIModelModel.Gpt4o20241120_polandcentral,
                "gpt-4o-2024-11-20:southcentralus" => OpenAIModelModel.Gpt4o20241120_southcentralus,
                "gpt-4o-2024-11-20:spaincentral" => OpenAIModelModel.Gpt4o20241120_spaincentral,
                "gpt-4o-2024-11-20:swedencentral" => OpenAIModelModel.Gpt4o20241120_swedencentral,
                "gpt-4o-2024-11-20:westeurope" => OpenAIModelModel.Gpt4o20241120_westeurope,
                "gpt-4o-2024-11-20:westus" => OpenAIModelModel.Gpt4o20241120_westus,
                "gpt-4o-2024-11-20:westus3" => OpenAIModelModel.Gpt4o20241120_westus3,
                "gpt-4o-mini" => OpenAIModelModel.Gpt4oMini,
                "gpt-4o-mini-2024-07-18" => OpenAIModelModel.Gpt4oMini20240718,
                "gpt-4o-mini-2024-07-18:eastus" => OpenAIModelModel.Gpt4oMini20240718_eastus,
                "gpt-4o-mini-2024-07-18:eastus2" => OpenAIModelModel.Gpt4oMini20240718_eastus2,
                "gpt-4o-mini-2024-07-18:northcentralus" => OpenAIModelModel.Gpt4oMini20240718_northcentralus,
                "gpt-4o-mini-2024-07-18:southcentralus" => OpenAIModelModel.Gpt4oMini20240718_southcentralus,
                "gpt-4o-mini-2024-07-18:westus" => OpenAIModelModel.Gpt4oMini20240718_westus,
                "gpt-4o-mini-2024-07-18:westus3" => OpenAIModelModel.Gpt4oMini20240718_westus3,
                "gpt-4o-mini-realtime-preview-2024-12-17" => OpenAIModelModel.Gpt4oMiniRealtimePreview20241217,
                "gpt-4o-realtime-preview-2024-10-01" => OpenAIModelModel.Gpt4oRealtimePreview20241001,
                "gpt-4o-realtime-preview-2024-12-17" => OpenAIModelModel.Gpt4oRealtimePreview20241217,
                "gpt-4o:australiaeast" => OpenAIModelModel.Gpt4o_australiaeast,
                "gpt-5" => OpenAIModelModel.Gpt5,
                "gpt-5-chat-latest" => OpenAIModelModel.Gpt5ChatLatest,
                "gpt-5-mini" => OpenAIModelModel.Gpt5Mini,
                "gpt-5-mini:eastus2" => OpenAIModelModel.Gpt5Mini_eastus2,
                "gpt-5-mini:germanywestcentral" => OpenAIModelModel.Gpt5Mini_germanywestcentral,
                "gpt-5-mini:polandcentral" => OpenAIModelModel.Gpt5Mini_polandcentral,
                "gpt-5-mini:spaincentral" => OpenAIModelModel.Gpt5Mini_spaincentral,
                "gpt-5-mini:swedencentral" => OpenAIModelModel.Gpt5Mini_swedencentral,
                "gpt-5-mini:westeurope" => OpenAIModelModel.Gpt5Mini_westeurope,
                "gpt-5-nano" => OpenAIModelModel.Gpt5Nano,
                "gpt-5-nano:eastus2" => OpenAIModelModel.Gpt5Nano_eastus2,
                "gpt-5-nano:swedencentral" => OpenAIModelModel.Gpt5Nano_swedencentral,
                "gpt-5.1" => OpenAIModelModel.Gpt51,
                "gpt-5.1-chat-latest" => OpenAIModelModel.Gpt51ChatLatest,
                "gpt-5.1:eastus2" => OpenAIModelModel.Gpt51_eastus2,
                "gpt-5.1:swedencentral" => OpenAIModelModel.Gpt51_swedencentral,
                "gpt-5.2" => OpenAIModelModel.Gpt52,
                "gpt-5.2-chat-latest" => OpenAIModelModel.Gpt52ChatLatest,
                "gpt-5.2:eastus2" => OpenAIModelModel.Gpt52_eastus2,
                "gpt-5.2:swedencentral" => OpenAIModelModel.Gpt52_swedencentral,
                "gpt-5.4" => OpenAIModelModel.Gpt54,
                "gpt-5.4-mini" => OpenAIModelModel.Gpt54Mini,
                "gpt-5.4-mini:australiaeast" => OpenAIModelModel.Gpt54Mini_australiaeast,
                "gpt-5.4-mini:eastus2" => OpenAIModelModel.Gpt54Mini_eastus2,
                "gpt-5.4-mini:swedencentral" => OpenAIModelModel.Gpt54Mini_swedencentral,
                "gpt-5.4-nano" => OpenAIModelModel.Gpt54Nano,
                "gpt-5.4-nano:eastus2" => OpenAIModelModel.Gpt54Nano_eastus2,
                "gpt-5.4-nano:swedencentral" => OpenAIModelModel.Gpt54Nano_swedencentral,
                "gpt-5.4:eastus2" => OpenAIModelModel.Gpt54_eastus2,
                "gpt-5.4:swedencentral" => OpenAIModelModel.Gpt54_swedencentral,
                "gpt-5.5" => OpenAIModelModel.Gpt55,
                "gpt-5.6-luna" => OpenAIModelModel.Gpt56Luna,
                "gpt-5.6-luna:australiaeast" => OpenAIModelModel.Gpt56Luna_australiaeast,
                "gpt-5.6-luna:westus3" => OpenAIModelModel.Gpt56Luna_westus3,
                "gpt-5.6-sol" => OpenAIModelModel.Gpt56Sol,
                "gpt-5.6-sol:westus3" => OpenAIModelModel.Gpt56Sol_westus3,
                "gpt-5.6-terra" => OpenAIModelModel.Gpt56Terra,
                "gpt-5.6-terra:westus3" => OpenAIModelModel.Gpt56Terra_westus3,
                "gpt-5:canadaeast" => OpenAIModelModel.Gpt5_canadaeast,
                "gpt-5:eastus" => OpenAIModelModel.Gpt5_eastus,
                "gpt-5:eastus2" => OpenAIModelModel.Gpt5_eastus2,
                "gpt-5:germanywestcentral" => OpenAIModelModel.Gpt5_germanywestcentral,
                "gpt-5:polandcentral" => OpenAIModelModel.Gpt5_polandcentral,
                "gpt-5:spaincentral" => OpenAIModelModel.Gpt5_spaincentral,
                "gpt-5:swedencentral" => OpenAIModelModel.Gpt5_swedencentral,
                "gpt-5:westeurope" => OpenAIModelModel.Gpt5_westeurope,
                "gpt-6-luna" => OpenAIModelModel.Gpt6Luna,
                "gpt-6-luna:australiaeast" => OpenAIModelModel.Gpt6Luna_australiaeast,
                "gpt-6.1-terra" => OpenAIModelModel.Gpt61Terra,
                "gpt-live-1" => OpenAIModelModel.GptLive1,
                "gpt-live-1.1" => OpenAIModelModel.GptLive11,
                "gpt-realtime-2" => OpenAIModelModel.GptRealtime2,
                "gpt-realtime-2025-08-28" => OpenAIModelModel.GptRealtime20250828,
                "gpt-realtime-mini-2025-12-15" => OpenAIModelModel.GptRealtimeMini20251215,
                "o1-mini" => OpenAIModelModel.O1Mini,
                "o1-mini-2024-09-12" => OpenAIModelModel.O1Mini20240912,
                "o3" => OpenAIModelModel.O3,
                "o3-mini" => OpenAIModelModel.O3Mini,
                "o4-mini" => OpenAIModelModel.O4Mini,
                _ => null,
            };
        }
    }
}