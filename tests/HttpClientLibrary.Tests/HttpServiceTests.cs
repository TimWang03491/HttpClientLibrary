using HttpClientLibrary.Http;
using HttpClientLibrary.Models;
using Moq;
using Moq.Protected;
using System.Net;
using System.Text.Json;

namespace HttpClientLibrary.Tests
{
    [TestFixture]
    public class HttpServiceTests
    {
        private Mock<HttpMessageHandler>? _mockHttpMessageHandler;
        private HttpClient? _httpClient;
        private HttpService? _httpService;

        [SetUp]
        public void SetUp()
        {
            _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_mockHttpMessageHandler.Object)
            {
                BaseAddress = new Uri("https://api.example.com/")
            };
            _httpService = new HttpService(_httpClient);
        }

        [TearDown]
        public void TearDown()
        {
            _httpClient?.Dispose();
        }

        #region Constructor Tests

        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenHttpClientIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new HttpService(null!));
        }

        #endregion

        #region GetAsync Tests

        [Test]
        public async Task GetAsync_ReturnsSuccessResponse_WhenApiReturnsData()
        {
            var expectedData = new TestUser { Id = 1, Name = "Test User" };
            var responseContent = JsonSerializer.Serialize(expectedData);

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent, System.Text.Encoding.UTF8, "application/json")
                });

            var result = await _httpService!.GetAsync<TestUser>("users/1", (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.That(result.Data, Is.Not.Null);
            Assert.That(result.Data!.Name, Is.EqualTo("Test User"));
            Assert.That(result.RawContent, Is.Null); // ????????
        }

        [Test]
        public async Task GetAsync_IncludesRawContent_WhenIncludeRawContentEnabled()
        {
            _httpService!.IncludeRawContent = true;
            var responseContent = "{\"id\":1,\"name\":\"Test User\"}";

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent, System.Text.Encoding.UTF8, "application/json")
                });

            var result = await _httpService.GetAsync<TestUser>("users/1", (Dictionary<string, string>?)null);

            Assert.That(result.Success, Is.True);
            Assert.That(result.RawContent, Is.EqualTo(responseContent));
        }

        [Test]
        public async Task GetAsync_ReturnsErrorResponse_WhenApiReturnsNotFound()
        {
            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NotFound,
                    Content = new StringContent("Not Found")
                });

            var result = await _httpService!.GetAsync<TestUser>("users/999", (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NotFound));
            Assert.That(result.RawContent, Is.EqualTo("Not Found"));
        }

        [Test]
        public async Task GetAsync_WithAuthentication_AddsBearerToken()
        {
            var auth = AuthenticationOptions.CreateBearer("test-token");
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                });

            await _httpService!.GetAsync<TestUser>("users/1", auth, null, CancellationToken.None);

            Assert.That(capturedRequest, Is.Not.Null);
            Assert.That(capturedRequest!.Headers.Authorization, Is.Not.Null);
            Assert.That(capturedRequest.Headers.Authorization!.Scheme, Is.EqualTo("Bearer"));
            Assert.That(capturedRequest.Headers.Authorization.Parameter, Is.EqualTo("test-token"));
        }

        [Test]
        public async Task GetAsync_WithApiKey_AddsApiKeyHeader()
        {
            var auth = AuthenticationOptions.CreateApiKey("secret-key");
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                });

            await _httpService!.GetAsync<TestUser>("users/1", auth);

            Assert.That(capturedRequest!.Headers.Contains("X-API-Key"), Is.True);
            Assert.That(capturedRequest.Headers.GetValues("X-API-Key").First(), Is.EqualTo("secret-key"));
        }

        [Test]
        public async Task GetAsync_WithHeaders_AddsCustomHeaders()
        {
            var headers = new Dictionary<string, string>
            {
                { "X-Custom-Header", "CustomValue" },
                { "X-Request-Id", "12345" }
            };
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                });

            await _httpService!.GetAsync<TestUser>("users/1", null, headers, CancellationToken.None);

            Assert.That(capturedRequest, Is.Not.Null);
            Assert.That(capturedRequest!.Headers.Contains("X-Custom-Header"), Is.True);
            Assert.That(capturedRequest.Headers.Contains("X-Request-Id"), Is.True);
        }

        [Test]
        public async Task GetAsync_ReturnsFailure_WhenJsonDeserializationFails()
        {
            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{ invalid-json", System.Text.Encoding.UTF8, "application/json")
                });

            var result = await _httpService!.GetAsync<TestUser>("users/1", (Dictionary<string, string>?)null);

            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorType, Is.EqualTo(nameof(JsonException)));
            Assert.That(result.Message, Does.Contain("JSON"));
            Assert.That(result.RawContent, Is.EqualTo("{ invalid-json"));
        }

        #endregion

        #region PostAsync Tests

        [Test]
        public async Task PostAsync_SendsCorrectData_WhenCalled()
        {
            var requestData = new TestUser { Name = "New User" };
            var responseData = new TestUser { Id = 1, Name = "New User" };
            var responseContent = JsonSerializer.Serialize(responseData);
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Created,
                    Content = new StringContent(responseContent, System.Text.Encoding.UTF8, "application/json")
                });

            var result = await _httpService!.PostAsync<TestUser, TestUser>("users", requestData, (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.Created));
            Assert.That(capturedRequest, Is.Not.Null);
            Assert.That(capturedRequest!.Method, Is.EqualTo(HttpMethod.Post));
        }

        [Test]
        public async Task PostAsync_WithAuthentication_AddsBasicAuth()
        {
            var auth = AuthenticationOptions.CreateBasic("user", "pass");
            var requestData = new TestUser { Name = "Test" };
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                });

            await _httpService!.PostAsync<TestUser, TestUser>("users", requestData, auth, null, CancellationToken.None);

            Assert.That(capturedRequest, Is.Not.Null);
            Assert.That(capturedRequest!.Headers.Authorization, Is.Not.Null);
            Assert.That(capturedRequest.Headers.Authorization!.Scheme, Is.EqualTo("Basic"));
        }

        #endregion

        #region PutAsync Tests

        [Test]
        public async Task PutAsync_UpdatesResource_WhenCalled()
        {
            var requestData = new TestUser { Name = "Updated User" };
            var responseContent = JsonSerializer.Serialize(new TestUser { Id = 1, Name = "Updated User" });
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent, System.Text.Encoding.UTF8, "application/json")
                });

            var result = await _httpService!.PutAsync<TestUser, TestUser>("users/1", requestData, (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.True);
            Assert.That(capturedRequest, Is.Not.Null);
            Assert.That(capturedRequest!.Method, Is.EqualTo(HttpMethod.Put));
        }

        #endregion

        #region DeleteAsync Tests

        [Test]
        public async Task DeleteAsync_DeletesResource_WhenCalled()
        {
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NoContent
                });

            var result = await _httpService!.DeleteAsync<object>("users/1", (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.True);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
            Assert.That(capturedRequest, Is.Not.Null);
            Assert.That(capturedRequest!.Method, Is.EqualTo(HttpMethod.Delete));
        }

        #endregion

        #region PatchAsync Tests

        [Test]
        public async Task PatchAsync_PatchesResource_WhenCalled()
        {
            var requestData = new TestUser { Name = "Patched User" };
            var responseContent = JsonSerializer.Serialize(new TestUser { Id = 1, Name = "Patched User" });
            HttpRequestMessage? capturedRequest = null;

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent, System.Text.Encoding.UTF8, "application/json")
                });

            var result = await _httpService!.PatchAsync<TestUser, TestUser>("users/1", requestData, (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.True);
            Assert.That(capturedRequest, Is.Not.Null);
            Assert.That(capturedRequest!.Method, Is.EqualTo(HttpMethod.Patch));
        }

        #endregion

        #region Error Handling Tests

        [Test]
        public async Task GetAsync_ReturnsFailure_WhenHttpRequestExceptionOccurs()
        {
            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("Network error"));

            var result = await _httpService!.GetAsync<TestUser>("users/1", (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorType, Is.EqualTo(nameof(HttpRequestException)));
            Assert.That(result.Message, Does.Contain("Network error"));
        }

        [Test]
        public async Task GetAsync_ReturnsFailure_WhenTimeoutOccurs()
        {
            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new TaskCanceledException("Timeout", new TimeoutException()));

            var result = await _httpService!.GetAsync<TestUser>("users/1", (Dictionary<string, string>?)null, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorType, Is.EqualTo(nameof(TimeoutException)));
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.RequestTimeout));
        }

        [Test]
        public void GetAsync_Throws_WhenOperationCancelled()
        {
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            _mockHttpMessageHandler!.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new TaskCanceledException());

            Assert.ThrowsAsync<TaskCanceledException>(async () =>
                await _httpService!.GetAsync<TestUser>("users/1", headers: null, cancellationToken: cts.Token));
        }

        #endregion

        #region Helper Classes

        private class TestUser
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        #endregion
    }
}
