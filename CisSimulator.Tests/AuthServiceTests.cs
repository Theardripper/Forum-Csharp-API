using System.Net;
using System.Text.Json;
using CisSimulator.Models;
using CisSimulator.Services;
using Moq;
using Moq.Protected;
using Xunit;

namespace CisSimulator.Tests
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsToken()
        {
            // Arrange
            var mockHandler = new Mock<HttpMessageHandler>();
            var response = new LoginResponse { Token = "mock-jwt-token" };
            
            mockHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(JsonSerializer.Serialize(response))
                });

            var httpClient = new HttpClient(mockHandler.Object) { BaseAddress = new Uri("http://localhost/") };
            var authService = new AuthService(httpClient);

            // Act
            var result = await authService.LoginAsync("user", "pass");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("mock-jwt-token", result.Token);
            
            mockHandler.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.Is<HttpRequestMessage>(req => 
                    req.Method == HttpMethod.Post && 
                    req.RequestUri.ToString().Contains("/api/auth/login")),
                ItExpr.IsAny<CancellationToken>()
            );
        }

        [Fact]
        public async Task LoginAsync_WithInvalidCredentials_ReturnsNull()
        {
            // Arrange
            var mockHandler = new Mock<HttpMessageHandler>();
            
            mockHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Unauthorized
                });

            var httpClient = new HttpClient(mockHandler.Object) { BaseAddress = new Uri("http://localhost/") };
            var authService = new AuthService(httpClient);

            // Act
            var result = await authService.LoginAsync("user", "wrong-pass");

            // Assert
            Assert.Null(result);
        }
    }
}
