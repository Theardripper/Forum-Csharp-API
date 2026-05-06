using CisSimulator.Models;
using Xunit;

namespace CisSimulator.Tests
{
    public class SimulatorOptionsExtendedTests
    {
        [Fact]
        public void Parse_WithApiUrlArgument_ReturnsCorrectUrl()
        {
            // Arrange
            string[] args = { "--api-url", "http://myserver:8080" };

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal("http://myserver:8080", options.ApiUrl);
        }

        [Fact]
        public void Parse_WithShortApiUrlFlag_ReturnsCorrectUrl()
        {
            // Arrange
            string[] args = { "-a", "http://myserver:9090" };

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal("http://myserver:9090", options.ApiUrl);
        }

        [Fact]
        public void Parse_WithoutApiUrl_UsesDefaultValue()
        {
            // Arrange
            string[] args = Array.Empty<string>();

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal("http://localhost:5116", options.ApiUrl);
        }

        [Fact]
        public void Parse_WithMissingApiUrlValue_ThrowsArgumentException()
        {
            // Arrange
            string[] args = { "--api-url" };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => SimulatorOptions.Parse(args));
        }

        [Fact]
        public void Parse_WithAllArguments_ReturnsCorrectOptions()
        {
            // Arrange
            string[] args = { "--users", "20", "--api-url", "http://prod:5000", "--auth-url", "http://auth:8080" };

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal(20, options.UserCount);
            Assert.Equal("http://prod:5000", options.ApiUrl);
            Assert.Equal("http://auth:8080", options.AuthUrl);
        }

        [Fact]
        public void Parse_WithShortFlags_ReturnsCorrectOptions()
        {
            // Arrange
            string[] args = { "-u", "50", "-a", "http://stage:3000" };

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal(50, options.UserCount);
            Assert.Equal("http://stage:3000", options.ApiUrl);
        }

        [Fact]
        public void Parse_WithAuthUrlArgument_ReturnsCorrectAuthUrl()
        {
            // Arrange
            string[] args = { "--auth-url", "http://auth-server:9090" };

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal("http://auth-server:9090", options.AuthUrl);
        }

        [Fact]
        public void Parse_WithoutAuthUrl_UsesDefaultValue()
        {
            // Arrange
            string[] args = Array.Empty<string>();

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal("http://localhost:8080", options.AuthUrl);
        }

        [Fact]
        public void Parse_WithMissingAuthUrlValue_ThrowsArgumentException()
        {
            // Arrange
            string[] args = { "--auth-url" };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => SimulatorOptions.Parse(args));
        }
    }
}
