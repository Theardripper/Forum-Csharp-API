using CisSimulator.Services;
using Xunit;

namespace CisSimulator.Tests
{
    public class DataGeneratorTests
    {
        [Fact]
        public void GenerateTopicTitle_ReturnsNonEmptyString()
        {
            // Act
            var title = DataGenerator.GenerateTopicTitle();

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(title));
        }

        [Fact]
        public void GenerateTopicDescription_ReturnsNonEmptyString()
        {
            // Act
            var description = DataGenerator.GenerateTopicDescription();

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(description));
        }

        [Fact]
        public void GenerateIdeaDescription_ReturnsStringWithAtLeast10Characters()
        {
            // Act
            var description = DataGenerator.GenerateIdeaDescription();

            // Assert
            Assert.True(description.Length >= 10,
                $"Descrição da ideia deve ter no mínimo 10 caracteres, mas teve {description.Length}.");
        }

        [Fact]
        public void GenerateUsername_ReturnsExpectedFormat()
        {
            // Act
            var username = DataGenerator.GenerateUsername(5);

            // Assert
            Assert.Equal("simulator_user_5", username);
        }

        [Fact]
        public void GeneratePassword_ReturnsNonEmptyString()
        {
            // Act
            var password = DataGenerator.GeneratePassword();

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(password));
        }

        [Fact]
        public void GenerateTopicTitle_ReturnsVariedResults()
        {
            // Act - gerar múltiplos títulos
            var titles = Enumerable.Range(0, 50)
                .Select(_ => DataGenerator.GenerateTopicTitle())
                .Distinct()
                .ToList();

            // Assert - deve ter mais de 1 título distinto (aleatoriedade)
            Assert.True(titles.Count > 1,
                "O gerador deve produzir variedade nos títulos.");
        }
    }
}
