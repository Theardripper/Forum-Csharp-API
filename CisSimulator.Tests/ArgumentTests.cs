using CisSimulator.Models;
using Xunit;

namespace CisSimulator.Tests
{
    public class ArgumentTests
    {
        [Fact]
        public void Parse_WithUsersArgument_ReturnsCorrectUserCount()
        {
            // Arrange
            string[] args = { "--users", "10" };

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal(10, options.UserCount);
        }

        [Fact]
        public void Parse_WithoutUsersArgument_UsesDefaultValue()
        {
            // Arrange
            string[] args = Array.Empty<string>();

            // Act
            var options = SimulatorOptions.Parse(args);

            // Assert
            Assert.Equal(1, options.UserCount); // Default is 1
        }
    }
}
