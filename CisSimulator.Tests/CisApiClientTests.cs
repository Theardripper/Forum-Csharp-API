using System.Net;
using System.Text.Json;
using CisSimulator.Models;
using CisSimulator.Services;
using Moq;
using Moq.Protected;
using Xunit;

namespace CisSimulator.Tests
{
    public class CisApiClientTests
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private CisApiClient CreateClientWithMock(HttpStatusCode statusCode, object? responseBody = null)
        {
            var mockHandler = new Mock<HttpMessageHandler>();

            var httpResponse = new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = responseBody != null
                    ? new StringContent(JsonSerializer.Serialize(responseBody, JsonOptions))
                    : new StringContent("")
            };

            mockHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(httpResponse);

            var httpClient = new HttpClient(mockHandler.Object)
            {
                BaseAddress = new Uri("http://localhost/")
            };

            return new CisApiClient(httpClient);
        }

        // ── Login Tests ─────────────────────────────────────

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsToken()
        {
            // Arrange
            var expectedResponse = new LoginResponse { Token = "mock-jwt-token" };
            var client = CreateClientWithMock(HttpStatusCode.OK, expectedResponse);

            // Act
            var result = await client.LoginAsync("user", "pass");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("mock-jwt-token", result.Token);
        }

        [Fact]
        public async Task LoginAsync_WithInvalidCredentials_ReturnsNull()
        {
            // Arrange
            var client = CreateClientWithMock(HttpStatusCode.Unauthorized);

            // Act
            var result = await client.LoginAsync("user", "wrong-pass");

            // Assert
            Assert.Null(result);
        }

        // ── Topic Tests ─────────────────────────────────────

        [Fact]
        public async Task CreateTopicAsync_WithSuccess_ReturnsTopicResponse()
        {
            // Arrange
            var expectedTopic = new TopicResponse
            {
                Id = 1,
                Title = "Test Topic",
                Description = "Test Description",
                Creator = "user1"
            };
            var client = CreateClientWithMock(HttpStatusCode.Created, expectedTopic);

            // Act
            var result = await client.CreateTopicAsync("Test Topic", "Test Description");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Topic", result.Title);
        }

        [Fact]
        public async Task CreateTopicAsync_WithServerError_ThrowsException()
        {
            // Arrange
            var client = CreateClientWithMock(HttpStatusCode.InternalServerError);

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(() =>
                client.CreateTopicAsync("Test", "Desc"));
        }

        [Fact]
        public async Task GetTopicsAsync_WithResults_ReturnsList()
        {
            // Arrange
            var pageResponse = new PageResponse<TopicResponse>
            {
                Content = new List<TopicResponse>
                {
                    new() { Id = 1, Title = "Topic 1" },
                    new() { Id = 2, Title = "Topic 2" }
                },
                TotalElements = 2,
                PageNumber = 0,
                PageSize = 50
            };
            var client = CreateClientWithMock(HttpStatusCode.OK, pageResponse);

            // Act
            var result = await client.GetTopicsAsync();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Topic 1", result[0].Title);
        }

        [Fact]
        public async Task GetTopicsAsync_WithServerError_ReturnsEmptyList()
        {
            // Arrange
            var client = CreateClientWithMock(HttpStatusCode.InternalServerError);

            // Act
            var result = await client.GetTopicsAsync();

            // Assert
            Assert.Empty(result);
        }

        // ── Idea Tests ──────────────────────────────────────

        [Fact]
        public async Task CreateIdeaAsync_WithSuccess_ReturnsIdeaResponse()
        {
            // Arrange
            var expectedIdea = new IdeaResponse
            {
                Id = 10,
                TopicId = 1,
                Content = "Great idea content here",
                AuthorLogin = "user1"
            };
            var client = CreateClientWithMock(HttpStatusCode.Created, expectedIdea);

            // Act
            var result = await client.CreateIdeaAsync(1, "Great idea content here");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
            Assert.Equal(1, result.TopicId);
        }

        [Fact]
        public async Task CreateIdeaAsync_WithNotFound_ThrowsException()
        {
            // Arrange
            var client = CreateClientWithMock(HttpStatusCode.NotFound);

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(() =>
                client.CreateIdeaAsync(999, "Ideia para tópico inexistente"));
        }

        // ── Vote Tests ──────────────────────────────────────

        [Fact]
        public async Task VoteAsync_WithSuccess_ReturnsTrue()
        {
            // Arrange
            var client = CreateClientWithMock(HttpStatusCode.OK);

            // Act
            var result = await client.VoteAsync(1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task VoteAsync_WithDuplicateOrInvalid_ReturnsFalse()
        {
            // Arrange
            var client = CreateClientWithMock(HttpStatusCode.BadRequest);

            // Act
            var result = await client.VoteAsync(1);

            // Assert
            Assert.False(result);
        }

        // ── Auth Token Tests ────────────────────────────────

        [Fact]
        public void SetAuthToken_SetsAuthenticationHeader()
        {
            // Arrange
            var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost/") };
            var client = new CisApiClient(httpClient);

            // Act
            client.SetAuthToken("test-token");

            // Assert
            Assert.True(client.IsAuthenticated);
        }

        [Fact]
        public void IsAuthenticated_WithoutToken_ReturnsFalse()
        {
            // Arrange
            var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost/") };
            var client = new CisApiClient(httpClient);

            // Assert
            Assert.False(client.IsAuthenticated);
        }
    }
}
