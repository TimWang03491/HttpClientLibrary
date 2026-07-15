using HttpClientLibrary.Enums;
using HttpClientLibrary.Models;

namespace HttpClientLibrary.Tests
{
    [TestFixture]
    public class AuthenticationOptionsTests
    {
        [Test]
        public void CreateBasic_ReturnsCorrectAuthenticationOptions()
        {
            // Arrange
            var username = "testuser";
            var password = "testpass";

            // Act
            var result = AuthenticationOptions.CreateBasic(username, password);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Type, Is.EqualTo(AuthenticationType.Basic));
            Assert.That(result.Username, Is.EqualTo(username));
            Assert.That(result.Password, Is.EqualTo(password));
        }

        [Test]
        public void CreateBearer_ReturnsCorrectAuthenticationOptions()
        {
            // Arrange
            var token = "test-bearer-token";

            // Act
            var result = AuthenticationOptions.CreateBearer(token);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Type, Is.EqualTo(AuthenticationType.Bearer));
            Assert.That(result.Token, Is.EqualTo(token));
        }

        [Test]
        public void CreateApiKey_ReturnsCorrectAuthenticationOptions_WithDefaultHeader()
        {
            // Arrange
            var apiKey = "test-api-key";

            // Act
            var result = AuthenticationOptions.CreateApiKey(apiKey);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Type, Is.EqualTo(AuthenticationType.ApiKey));
            Assert.That(result.ApiKey, Is.EqualTo(apiKey));
            Assert.That(result.ApiKeyHeaderName, Is.EqualTo("X-API-Key"));
        }

        [Test]
        public void CreateApiKey_ReturnsCorrectAuthenticationOptions_WithCustomHeader()
        {
            // Arrange
            var apiKey = "test-api-key";
            var customHeader = "X-Custom-API-Key";

            // Act
            var result = AuthenticationOptions.CreateApiKey(apiKey, customHeader);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Type, Is.EqualTo(AuthenticationType.ApiKey));
            Assert.That(result.ApiKey, Is.EqualTo(apiKey));
            Assert.That(result.ApiKeyHeaderName, Is.EqualTo(customHeader));
        }

        [Test]
        public void Constructor_SetsDefaultValues()
        {
            // Act
            var result = new AuthenticationOptions();

            // Assert
            Assert.That(result.Type, Is.EqualTo(AuthenticationType.None));
            Assert.That(result.ApiKeyHeaderName, Is.EqualTo("X-API-Key"));
            Assert.That(result.Username, Is.Null);
            Assert.That(result.Password, Is.Null);
            Assert.That(result.Token, Is.Null);
            Assert.That(result.ApiKey, Is.Null);
            Assert.That(result.CustomHeaders, Is.Null);
        }

        [Test]
        public void CustomHeaders_CanBeSet()
        {
            // Arrange
            var auth = new AuthenticationOptions
            {
                Type = AuthenticationType.Custom,
                CustomHeaders = new Dictionary<string, string>
                {
                    { "X-Custom-1", "Value1" },
                    { "X-Custom-2", "Value2" }
                }
            };

            // Assert
            Assert.That(auth.CustomHeaders, Is.Not.Null);
            Assert.That(auth.CustomHeaders.Count, Is.EqualTo(2));
            Assert.That(auth.CustomHeaders["X-Custom-1"], Is.EqualTo("Value1"));
            Assert.That(auth.CustomHeaders["X-Custom-2"], Is.EqualTo("Value2"));
        }

        [Test]
        public void CreateCustom_ReturnsCorrectAuthenticationOptions()
        {
            var headers = new Dictionary<string, string>
            {
                { "X-Custom-1", "Value1" }
            };

            var result = AuthenticationOptions.CreateCustom(headers);

            Assert.That(result.Type, Is.EqualTo(AuthenticationType.Custom));
            Assert.That(result.CustomHeaders, Is.SameAs(headers));
        }
    }
}