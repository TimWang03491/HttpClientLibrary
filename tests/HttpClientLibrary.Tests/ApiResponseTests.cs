using HttpClientLibrary.Models;
using System.Net;

namespace HttpClientLibrary.Tests
{
    [TestFixture]
    public class ApiResponseTests
    {
        [Test]
        public void CreateFailure_ReturnsFailedResponse()
        {
            // Arrange
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var message = "Test error message";
            var errorType = "TestException";

            // Act
            var result = ApiResponse<string>.CreateFailure(statusCode, message, errorType);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Success, Is.False);
            Assert.That(result.StatusCode, Is.EqualTo(statusCode));
            Assert.That(result.Message, Is.EqualTo(message));
            Assert.That(result.ErrorType, Is.EqualTo(errorType));
            Assert.That(result.Data, Is.Null);
            Assert.That(result.RawContent, Is.Null);
        }

        [Test]
        public void ApiResponse_PropertiesCanBeSet()
        {
            // Arrange & Act
            var response = new ApiResponse<string>
            {
                Success = true,
                StatusCode = 200,
                Message = "OK",
                Data = "Test data",
                RawContent = "{\"data\":\"Test data\"}",
                ErrorType = null
            };

            // Assert
            Assert.That(response.Success, Is.True);
            Assert.That(response.StatusCode, Is.EqualTo(200));
            Assert.That(response.Message, Is.EqualTo("OK"));
            Assert.That(response.Data, Is.EqualTo("Test data"));
            Assert.That(response.RawContent, Is.EqualTo("{\"data\":\"Test data\"}"));
            Assert.That(response.ErrorType, Is.Null);
        }

        [Test]
        public void ApiResponse_SupportsComplexTypes()
        {
            // Arrange
            var complexData = new TestData { Id = 1, Name = "Test", Items = new[] { 1, 2, 3 } };

            // Act
            var response = new ApiResponse<TestData>
            {
                Success = true,
                StatusCode = 200,
                Data = complexData
            };

            // Assert
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data.Id, Is.EqualTo(1));
            Assert.That(response.Data.Name, Is.EqualTo("Test"));
            Assert.That(response.Data.Items, Has.Length.EqualTo(3));
        }

        private class TestData
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int[] Items { get; set; } = Array.Empty<int>();
        }
    }
}
