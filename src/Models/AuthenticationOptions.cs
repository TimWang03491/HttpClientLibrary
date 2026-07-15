using HttpClientLibrary.Enums;

namespace HttpClientLibrary.Models
{
    /// <summary>
    /// 身份驗證選項
    /// </summary>
    public class AuthenticationOptions
    {
        /// <summary>
        /// 身份驗證類型
        /// </summary>
        public AuthenticationType Type { get; set; } = AuthenticationType.None;

        /// <summary>
        /// 使用者名稱 (用於 Basic Authentication)
        /// </summary>
        public string? Username { get; set; }

        /// <summary>
        /// 密碼 (用於 Basic Authentication)
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Bearer Token (用於 Bearer Authentication)
        /// </summary>
        public string? Token { get; set; }

        /// <summary>
        /// API Key (用於 API Key Authentication)
        /// </summary>
        public string? ApiKey { get; set; }

        /// <summary>
        /// API Key 的標頭名稱 (預設為 "X-API-Key")
        /// </summary>
        public string ApiKeyHeaderName { get; set; } = "X-API-Key";

        /// <summary>
        /// 自訂身份驗證標頭
        /// </summary>
        public Dictionary<string, string>? CustomHeaders { get; set; }

        /// <summary>
        /// 建立 Basic Authentication
        /// </summary>
        public static AuthenticationOptions CreateBasic(string username, string password)
        {
            return new AuthenticationOptions
            {
                Type = AuthenticationType.Basic,
                Username = username,
                Password = password
            };
        }

        /// <summary>
        /// 建立 Bearer Token Authentication
        /// </summary>
        public static AuthenticationOptions CreateBearer(string token)
        {
            return new AuthenticationOptions
            {
                Type = AuthenticationType.Bearer,
                Token = token
            };
        }

        /// <summary>
        /// 建立 API Key Authentication
        /// </summary>
        public static AuthenticationOptions CreateApiKey(string apiKey, string headerName = "X-API-Key")
        {
            return new AuthenticationOptions
            {
                Type = AuthenticationType.ApiKey,
                ApiKey = apiKey,
                ApiKeyHeaderName = headerName
            };
        }

        /// <summary>
        /// 建立自訂標頭身份驗證
        /// </summary>
        public static AuthenticationOptions CreateCustom(Dictionary<string, string> customHeaders)
        {
            return new AuthenticationOptions
            {
                Type = AuthenticationType.Custom,
                CustomHeaders = customHeaders
            };
        }
    }
}
