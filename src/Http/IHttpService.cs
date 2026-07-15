using HttpClientLibrary.Enums;
using HttpClientLibrary.Models;

namespace HttpClientLibrary.Http
{
    /// <summary>
    /// 提供 HTTP 請求服務的介面，支援 GET、POST、PUT、DELETE、PATCH 等操作
    /// <example>
    /// 基本使用範例:
    /// <code>
    /// // 1. 註冊服務 (在 Program.cs 或 Startup.cs)
    /// services.AddHttpClient&lt;IHttpService, HttpService&gt;();
    /// 
    /// // 2. 注入並使用
    /// public class MyService
    /// {
    ///     private readonly IHttpService _httpService;
    ///     
    ///     public MyService(IHttpService httpService)
    ///     {
    ///         _httpService = httpService;
    ///     }
    ///     
    ///     public async Task&lt;User&gt; GetUserAsync(int id)
    ///     {
    ///         var response = await _httpService.GetAsync&lt;User&gt;($"https://api.example.com/users/{id}");
    ///         return response.Success ? response.Data : null;
    ///     }
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public interface IHttpService
    {
        /// <summary>
        /// 執行 GET 請求（不含身份驗證）
        /// <example>
        /// <code>
        /// // 簡單的 GET 請求
        /// var response = await httpService.GetAsync&lt;User&gt;("https://api.example.com/users/1");
        /// if (response.Success)
        /// {
        ///     Console.WriteLine($"User: {response.Data.Name}");
        /// }
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="T">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<T>> GetAsync<T>(
            string url,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 GET 請求（含身份驗證）
        /// <example>
        /// <code>
        /// // 使用 Bearer Token
        /// var auth = AuthenticationOptions.CreateBearer("your-token-here");
        /// var response = await httpService.GetAsync&lt;User&gt;(
        ///     "https://api.example.com/users/1",
        ///     authentication: auth
        /// );
        /// 
        /// // 使用 API Key
        /// var apiKeyAuth = AuthenticationOptions.CreateApiKey("your-api-key");
        /// var response2 = await httpService.GetAsync&lt;Product[]&gt;(
        ///     "https://api.example.com/products",
        ///     authentication: apiKeyAuth
        /// );
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="T">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="authentication">身份驗證選項</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<T>> GetAsync<T>(
            string url,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 POST 請求（不含身份驗證）
        /// <example>
        /// <code>
        /// // 建立新使用者
        /// var newUser = new { Name = "John", Email = "john@example.com" };
        /// var response = await httpService.PostAsync&lt;object, User&gt;(
        ///     "https://api.example.com/users",
        ///     newUser
        /// );
        /// if (response.Success)
        /// {
        ///     Console.WriteLine($"Created User ID: {response.Data.Id}");
        /// }
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="TRequest">請求主體的型別</typeparam>
        /// <typeparam name="TResponse">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="body">請求主體內容</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 POST 請求（含身份驗證）
        /// <example>
        /// <code>
        /// // 使用 Basic Authentication 登入
        /// var credentials = AuthenticationOptions.CreateBasic("username", "password");
        /// var loginData = new { Email = "user@example.com" };
        /// var response = await httpService.PostAsync&lt;object, LoginResponse&gt;(
        ///     "https://api.example.com/auth/login",
        ///     loginData,
        ///     authentication: credentials
        /// );
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="TRequest">請求主體的型別</typeparam>
        /// <typeparam name="TResponse">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="body">請求主體內容</param>
        /// <param name="authentication">身份驗證選項</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 PUT 請求（不含身份驗證）
        /// <example>
        /// <code>
        /// // 更新使用者資料
        /// var updateUser = new { Name = "John Updated", Email = "john.new@example.com" };
        /// var response = await httpService.PutAsync&lt;object, User&gt;(
        ///     "https://api.example.com/users/1",
        ///     updateUser
        /// );
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="TRequest">請求主體的型別</typeparam>
        /// <typeparam name="TResponse">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="body">請求主體內容</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 PUT 請求（含身份驗證）
        /// <example>
        /// <code>
        /// // 使用 Bearer Token 更新資料
        /// var auth = AuthenticationOptions.CreateBearer("your-token");
        /// var updateData = new { Status = "Active" };
        /// var response = await httpService.PutAsync&lt;object, User&gt;(
        ///     "https://api.example.com/users/1",
        ///     updateData,
        ///     authentication: auth
        /// );
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="TRequest">請求主體的型別</typeparam>
        /// <typeparam name="TResponse">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="body">請求主體內容</param>
        /// <param name="authentication">身份驗證選項</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 DELETE 請求（不含身份驗證）
        /// <example>
        /// <code>
        /// // 刪除使用者
        /// var response = await httpService.DeleteAsync&lt;object&gt;("https://api.example.com/users/1");
        /// if (response.Success)
        /// {
        ///     Console.WriteLine("User deleted successfully");
        /// }
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="T">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<T>> DeleteAsync<T>(
            string url,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 DELETE 請求（含身份驗證）
        /// <example>
        /// <code>
        /// // 使用 Bearer Token 刪除資料
        /// var auth = AuthenticationOptions.CreateBearer("your-token");
        /// var response = await httpService.DeleteAsync&lt;object&gt;(
        ///     "https://api.example.com/users/1",
        ///     authentication: auth
        /// );
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="T">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="authentication">身份驗證選項</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<T>> DeleteAsync<T>(
            string url,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 PATCH 請求（不含身份驗證）
        /// </summary>
        Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 執行 PATCH 請求（含身份驗證）
        /// <example>
        /// <code>
        /// // 部分更新使用者資料
        /// var auth = AuthenticationOptions.CreateBearer("your-token");
        /// var patchData = new { Email = "newemail@example.com" };
        /// var response = await httpService.PatchAsync&lt;object, User&gt;(
        ///     "https://api.example.com/users/1",
        ///     patchData,
        ///     authentication: auth
        /// );
        /// </code>
        /// </example>
        /// </summary>
        /// <typeparam name="TRequest">請求主體的型別</typeparam>
        /// <typeparam name="TResponse">回應資料的型別</typeparam>
        /// <param name="url">請求的 URL</param>
        /// <param name="body">請求主體內容</param>
        /// <param name="authentication">身份驗證選項</param>
        /// <param name="headers">自訂的 HTTP 標頭</param>
        /// <param name="cancellationToken">取消權杖</param>
        /// <returns>包含回應資料的 ApiResponse 物件</returns>
        Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default);
    }
}
