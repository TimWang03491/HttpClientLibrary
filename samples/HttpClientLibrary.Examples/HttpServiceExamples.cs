using HttpClientLibrary.Http;
using HttpClientLibrary.Models;

namespace HttpClientLibrary.Examples
{
    /// <summary>
    /// HttpService 使用範例集合（示範專案，非正式公開 API）
    /// </summary>
    public class HttpServiceExamples
    {
        private readonly IHttpService _httpService;

        public HttpServiceExamples(IHttpService httpService)
        {
            _httpService = httpService;
        }

        /// <summary>
        /// 範例 1: 簡單的 GET 請求
        /// </summary>
        public async Task Example1_SimpleGetAsync()
        {
            var response = await _httpService.GetAsync<User>(
                "https://jsonplaceholder.typicode.com/users/1",
                headers: null,
                cancellationToken: CancellationToken.None
            );

            if (response.Success)
            {
                Console.WriteLine($"使用者名稱: {response.Data?.Name}");
                Console.WriteLine($"Email: {response.Data?.Email}");
            }
            else
            {
                Console.WriteLine($"請求失敗: {response.Message}");
            }
        }

        /// <summary>
        /// 範例 2: 使用 Bearer Token 的 GET 請求
        /// </summary>
        public async Task Example2_GetWithBearerTokenAsync()
        {
            var auth = AuthenticationOptions.CreateBearer("your-jwt-token-here");

            var response = await _httpService.GetAsync<UserProfile>(
                "https://api.example.com/me",
                authentication: auth
            );

            if (response.Success)
            {
                Console.WriteLine($"歡迎, {response.Data?.Username}!");
            }
        }

        /// <summary>
        /// 範例 3: 使用 API Key 的 GET 請求
        /// </summary>
        public async Task Example3_GetWithApiKeyAsync()
        {
            var auth = AuthenticationOptions.CreateApiKey("your-api-key", "X-API-Key");

            var response = await _httpService.GetAsync<Product[]>(
                "https://api.example.com/products",
                authentication: auth
            );

            if (response.Success && response.Data != null)
            {
                Console.WriteLine($"取得 {response.Data.Length} 個產品");
            }
        }

        /// <summary>
        /// 範例 4: POST 請求建立新資源
        /// </summary>
        public async Task Example4_PostCreateResourceAsync()
        {
            var newUser = new CreateUserRequest
            {
                Name = "John Doe",
                Email = "john@example.com",
                Username = "johndoe"
            };

            var response = await _httpService.PostAsync<CreateUserRequest, User>(
                "https://jsonplaceholder.typicode.com/users",
                newUser,
                headers: null,
                cancellationToken: CancellationToken.None
            );

            if (response.Success)
            {
                Console.WriteLine($"已建立使用者，ID: {response.Data?.Id}");
            }
        }

        /// <summary>
        /// 範例 5: 使用 Basic Authentication 的 POST 請求
        /// </summary>
        public async Task Example5_PostWithBasicAuthAsync()
        {
            var auth = AuthenticationOptions.CreateBasic("username", "password");

            var loginData = new { Email = "user@example.com" };

            var response = await _httpService.PostAsync<object, LoginResponse>(
                "https://api.example.com/auth/login",
                loginData,
                authentication: auth
            );

            if (response.Success)
            {
                Console.WriteLine($"登入成功，Token: {response.Data?.Token}");
            }
        }

        /// <summary>
        /// 範例 6: PUT 請求更新資源
        /// </summary>
        public async Task Example6_PutUpdateResourceAsync()
        {
            var auth = AuthenticationOptions.CreateBearer("your-token");

            var updateData = new UpdateUserRequest
            {
                Name = "John Updated",
                Email = "john.new@example.com"
            };

            var response = await _httpService.PutAsync<UpdateUserRequest, User>(
                "https://api.example.com/users/1",
                updateData,
                authentication: auth
            );

            if (response.Success)
            {
                Console.WriteLine("使用者資料已更新");
            }
        }

        /// <summary>
        /// 範例 7: PATCH 請求部分更新
        /// </summary>
        public async Task Example7_PatchPartialUpdateAsync()
        {
            var auth = AuthenticationOptions.CreateBearer("your-token");

            var patchData = new { Email = "newemail@example.com" };

            var response = await _httpService.PatchAsync<object, User>(
                "https://api.example.com/users/1",
                patchData,
                authentication: auth
            );

            if (response.Success)
            {
                Console.WriteLine("Email 已更新");
            }
        }

        /// <summary>
        /// 範例 8: DELETE 請求刪除資源
        /// </summary>
        public async Task Example8_DeleteResourceAsync()
        {
            var auth = AuthenticationOptions.CreateBearer("your-token");

            var response = await _httpService.DeleteAsync<object>(
                "https://api.example.com/users/1",
                authentication: auth
            );

            if (response.Success)
            {
                Console.WriteLine("使用者已刪除");
            }
        }

        /// <summary>
        /// 範例 9: 使用自訂 Headers
        /// </summary>
        public async Task Example9_WithCustomHeadersAsync()
        {
            var headers = new Dictionary<string, string>
            {
                { "X-Custom-Header", "custom-value" },
                { "Accept-Language", "zh-TW" }
            };

            var response = await _httpService.GetAsync<User>(
                "https://api.example.com/users/1",
                headers: headers,
                cancellationToken: CancellationToken.None
            );

            if (response.Success)
            {
                Console.WriteLine($"使用者: {response.Data?.Name}");
            }
        }

        /// <summary>
        /// 範例 10: 使用 CancellationToken（取消時會拋出 OperationCanceledException）
        /// </summary>
        public async Task Example10_WithCancellationTokenAsync()
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

            try
            {
                var response = await _httpService.GetAsync<User[]>(
                    "https://api.example.com/users",
                    headers: null,
                    cancellationToken: cts.Token
                );

                if (response.Success)
                {
                    Console.WriteLine($"取得 {response.Data?.Length} 位使用者");
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("請求已取消");
            }
        }

        /// <summary>
        /// 範例 11: 錯誤處理
        /// </summary>
        public async Task Example11_ErrorHandlingAsync()
        {
            var response = await _httpService.GetAsync<User>(
                "https://api.example.com/users/999999",
                headers: null,
                cancellationToken: CancellationToken.None
            );

            if (!response.Success)
            {
                Console.WriteLine($"狀態碼: {response.StatusCode}");
                Console.WriteLine($"錯誤類型: {response.ErrorType}");
                Console.WriteLine($"錯誤訊息: {response.Message}");
                Console.WriteLine($"原始回應: {response.RawContent}");
            }
        }
    }

    #region 範例用的資料模型

    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
    }

    public class UserProfile
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Avatar { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
    }

    public class CreateUserRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
    }

    public class UpdateUserRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
    }

    public class LoginResponse
    {
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    #endregion
}
