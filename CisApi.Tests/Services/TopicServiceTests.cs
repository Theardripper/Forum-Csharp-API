namespace CisApi.Tests.Services;

public class TopicServiceTests
{
    [Fact]
    public void CreateTopic_ShouldCreateSuccessfully()
    {
        
        //Arrange
        var service = new TopicServiceTests();
        var request = new CreateTopicRequest
        {
            Title = "Novo tópico",
            Description = "Descrição teste"
        };
        
        // Act
        var result = service.Create(request, "pedro");
        
        //Assert
        Assert.NotNull(result);
        Assert.Equal("Novo tópico", result.Title);
        Assert.Equal("pedro", result.Creator);
    }
}