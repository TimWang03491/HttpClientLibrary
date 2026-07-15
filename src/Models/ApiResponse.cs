namespace HttpClientLibrary.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public string? RawContent { get; set; }

        /// <summary>
        /// 錯誤類型名稱（例如 HttpRequestException、JsonException、TimeoutException）
        /// </summary>
        public string? ErrorType { get; set; }

        public static ApiResponse<T> CreateFailure(int statusCode, string message, string errorType)
        {
            return new ApiResponse<T>
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Data = default,
                RawContent = null,
                ErrorType = errorType
            };
        }
    }
}
