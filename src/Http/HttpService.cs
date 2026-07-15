using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using HttpClientLibrary.Models;
using HttpClientLibrary.Enums;

namespace HttpClientLibrary.Http
{
    public class HttpService : IHttpService
    {
        private readonly HttpClient _httpClient;

        private static readonly JsonSerializerOptions s_jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false
        };

        /// <summary>
        /// 為 true 時，成功回應也會保留 RawContent（預設僅在失敗時保留）。
        /// </summary>
        public bool IncludeRawContent { get; set; }

        public HttpService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        // 保留原有方法以維持向後相容
        public async Task<ApiResponse<T>> GetAsync<T>(
            string url,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            return await GetAsync<T>(url, null, headers, cancellationToken);
        }

        public async Task<ApiResponse<T>> GetAsync<T>(
            string url,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            ApplyAuthentication(request, authentication);
            AddHeaders(request, headers);
            return await SendAsync<T>(request, cancellationToken);
        }

        public async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync<TRequest, TResponse>(url, body, null, headers, cancellationToken);
        }

        public async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = CreateJsonContent(body)
            };

            ApplyAuthentication(request, authentication);
            AddHeaders(request, headers);
            return await SendAsync<TResponse>(request, cancellationToken);
        }

        public async Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            return await PutAsync<TRequest, TResponse>(url, body, null, headers, cancellationToken);
        }

        public async Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = CreateJsonContent(body)
            };

            ApplyAuthentication(request, authentication);
            AddHeaders(request, headers);
            return await SendAsync<TResponse>(request, cancellationToken);
        }

        public async Task<ApiResponse<T>> DeleteAsync<T>(
            string url,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            return await DeleteAsync<T>(url, null, headers, cancellationToken);
        }

        public async Task<ApiResponse<T>> DeleteAsync<T>(
            string url,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, url);
            ApplyAuthentication(request, authentication);
            AddHeaders(request, headers);
            return await SendAsync<T>(request, cancellationToken);
        }

        public async Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            return await PatchAsync<TRequest, TResponse>(url, body, null, headers, cancellationToken);
        }

        public async Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            AuthenticationOptions? authentication = null,
            Dictionary<string, string>? headers = null,
            CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = CreateJsonContent(body)
            };

            ApplyAuthentication(request, authentication);
            AddHeaders(request, headers);
            return await SendAsync<TResponse>(request, cancellationToken);
        }

        private async Task<ApiResponse<T>> SendAsync<T>(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            try
            {
                using var response = await _httpClient.SendAsync(request, cancellationToken);
                var rawContent = await response.Content.ReadAsStringAsync(cancellationToken);

                T? data = default;
                string? deserializeError = null;

                if (!string.IsNullOrWhiteSpace(rawContent) &&
                    IsJsonMediaType(response.Content.Headers.ContentType?.MediaType))
                {
                    try
                    {
                        data = JsonSerializer.Deserialize<T>(rawContent, s_jsonOptions);
                    }
                    catch (JsonException ex)
                    {
                        deserializeError = ex.Message;
                    }
                }

                if (deserializeError is not null)
                {
                    return new ApiResponse<T>
                    {
                        Success = false,
                        StatusCode = (int)response.StatusCode,
                        Message = $"JSON 反序列化失敗: {deserializeError}",
                        Data = default,
                        RawContent = rawContent,
                        ErrorType = nameof(JsonException)
                    };
                }

                var success = response.IsSuccessStatusCode;
                return new ApiResponse<T>
                {
                    Success = success,
                    StatusCode = (int)response.StatusCode,
                    Message = response.ReasonPhrase,
                    Data = data,
                    // 成功時預設不保留原文，降低記憶體壓力；失敗或明確要求時才保留
                    RawContent = (!success || IncludeRawContent) ? rawContent : null
                };
            }
            catch (HttpRequestException ex)
            {
                return ApiResponse<T>.CreateFailure(
                    statusCode: 0,
                    message: $"HTTP 請求失敗: {ex.Message}",
                    errorType: nameof(HttpRequestException)
                );
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // 呼叫端取消：遵循 .NET 慣例再拋出
                throw;
            }
            catch (OperationCanceledException)
            {
                // HttpClient 逾時通常會以 TaskCanceledException / OperationCanceledException 呈現
                return ApiResponse<T>.CreateFailure(
                    statusCode: (int)HttpStatusCode.RequestTimeout,
                    message: "請求逾時",
                    errorType: nameof(TimeoutException)
                );
            }
            catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
            {
                return ApiResponse<T>.CreateFailure(
                    statusCode: (int)HttpStatusCode.InternalServerError,
                    message: $"發生未預期的錯誤: {ex.GetType().Name}",
                    errorType: ex.GetType().Name
                );
            }
        }

        private static bool IsJsonMediaType(string? mediaType)
        {
            if (string.IsNullOrWhiteSpace(mediaType))
            {
                return false;
            }

            return mediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase)
                   || mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 套用身份驗證到請求
        /// </summary>
        private static void ApplyAuthentication(HttpRequestMessage request, AuthenticationOptions? authentication)
        {
            if (authentication is null)
            {
                return;
            }

            switch (authentication.Type)
            {
                case AuthenticationType.Basic:
                    if (!string.IsNullOrWhiteSpace(authentication.Username))
                    {
                        var credentials = Convert.ToBase64String(
                            Encoding.UTF8.GetBytes($"{authentication.Username}:{authentication.Password ?? string.Empty}"));
                        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                    }
                    break;

                case AuthenticationType.Bearer:
                    if (!string.IsNullOrWhiteSpace(authentication.Token))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authentication.Token);
                    }
                    break;

                case AuthenticationType.ApiKey:
                    if (!string.IsNullOrWhiteSpace(authentication.ApiKey))
                    {
                        request.Headers.TryAddWithoutValidation(authentication.ApiKeyHeaderName, authentication.ApiKey);
                    }
                    break;

                case AuthenticationType.Custom:
                    if (authentication.CustomHeaders != null)
                    {
                        foreach (var (key, value) in authentication.CustomHeaders)
                        {
                            request.Headers.TryAddWithoutValidation(key, value);
                        }
                    }
                    break;

                case AuthenticationType.None:
                default:
                    break;
            }
        }

        private static HttpContent CreateJsonContent<T>(T body)
        {
            if (body is null)
            {
                return new StringContent(string.Empty, Encoding.UTF8, "application/json");
            }

            return JsonContent.Create(body, options: s_jsonOptions);
        }

        private static void AddHeaders(
            HttpRequestMessage request,
            Dictionary<string, string>? headers)
        {
            if (headers is null || headers.Count == 0)
            {
                return;
            }

            foreach (var (key, value) in headers)
            {
                if (string.IsNullOrWhiteSpace(key))
                {
                    continue;
                }

                if (key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    if (AuthenticationHeaderValue.TryParse(value, out var authHeader))
                    {
                        request.Headers.Authorization = authHeader;
                    }
                }
                else if (key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                else
                {
                    request.Headers.TryAddWithoutValidation(key, value);
                }
            }
        }
    }
}
