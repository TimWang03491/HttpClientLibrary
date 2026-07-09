using System.Net;
using System.Net.Http.Headers;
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

                if (!string.IsNullOrWhiteSpace(rawContent) &&
                    response.Content.Headers.ContentType?.MediaType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
                {
                    try
                    {
                        data = JsonSerializer.Deserialize<T>(rawContent, s_jsonOptions);
                    }
                    catch (JsonException)
                    {
                        // JSON 反序列化失敗，保留 data 為 default
                    }
                }

                return new ApiResponse<T>
                {
                    Success = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    Message = response.ReasonPhrase,
                    Data = data,
                    RawContent = rawContent
                };
            }
            catch (HttpRequestException ex)
            {
                return ApiResponse<T>.CreateFailure(
                    statusCode: 0,
                    message: $"HTTP 請求失敗: {ex.Message}",
                    errorType: "HttpRequestException"
                );
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                return ApiResponse<T>.CreateFailure(
                    statusCode: (int)HttpStatusCode.RequestTimeout,
                    message: "請求逾時",
                    errorType: "TimeoutException"
                );
            }
            catch (TaskCanceledException)
            {
                return ApiResponse<T>.CreateFailure(
                    statusCode: 499,
                    message: "請求已取消",
                    errorType: "OperationCanceledException"
                );
            }
            catch (Exception ex) when (ex is not OutOfMemoryException && ex is not StackOverflowException)
            {
                return ApiResponse<T>.CreateFailure(
                    statusCode: (int)HttpStatusCode.InternalServerError,
                    message: $"發生未預期的錯誤: {ex.GetType().Name}",
                    errorType: ex.GetType().Name
                );
            }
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
                    // 不需要身份驗證
                    break;
            }
        }

        private static StringContent CreateJsonContent<T>(T body)
        {
            if (body is null)
            {
                return new StringContent(string.Empty, Encoding.UTF8, "application/json");
            }

            var json = JsonSerializer.Serialize(body, s_jsonOptions);
            return new StringContent(json, Encoding.UTF8, "application/json");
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
