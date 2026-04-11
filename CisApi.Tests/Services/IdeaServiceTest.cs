using CisApi.Data;
using CisApi.DTOs.Requests;
using CisApi.Models;
using CisApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CisApi.Tests;

public class IdeaServiceTests
{
    private AppDbContext GetDatabaseContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateIdeaAsync_ShouldSaveIdea_WhenDataIsValid()
    {
        var context = GetDatabaseContext();
        var service = new IdeaService(context);

        
        var topic = new Topic 
        { 
            Title = "Tópico test", 
            Description = "Description test", 
            CreatorLogin = "eduardo@jala.university" 
        };
        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        var request = new CreateIdeaRequest 
        { 
            Content = "This main ideia." 
        };
        var authorLogin = "aluno@jala.university";
        
        var result = await service.CreateIdeaAsync(topic.Id, request, authorLogin);
        
        Assert.NotNull(result);
        Assert.Equal(request.Content, result.Content);
        Assert.Equal(authorLogin, result.AuthorLogin);
        Assert.Equal(topic.Id, result.TopicId);
        
        var ideaInDb = await context.Ideas.FirstOrDefaultAsync(i => i.Id == result.Id);
        Assert.NotNull(ideaInDb);
    }

    [Fact]
    public async Task CreateIdeaAsync_ShouldThrowException_WhenTopicDoesNotExist()
    {
        // Arrange
        var context = GetDatabaseContext();
        var service = new IdeaService(context);
        var request = new CreateIdeaRequest { Content = "Idea orphan" };

        
        var exception = await Assert.ThrowsAsync<Exception>(() => 
            service.CreateIdeaAsync(999, request, "eduardo"));
        
        Assert.Equal("Topic not found.", exception.Message);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_ShouldReturnOnlyIdeasFromSpecificTopic()
    {
        
        var context = GetDatabaseContext();
        var service = new IdeaService(context);

        var topic1 = new Topic { Title = "T1", CreatorLogin = "L", Description = "D" };
        var topic2 = new Topic { Title = "T2", CreatorLogin = "L", Description = "D" };
        context.Topics.AddRange(topic1, topic2);
        await context.SaveChangesAsync();

        context.Ideas.Add(new Idea { TopicId = topic1.Id, Content = "Ideia T1", AuthorLogin = "A" });
        context.Ideas.Add(new Idea { TopicId = topic2.Id, Content = "Ideia T2", AuthorLogin = "A" });
        await context.SaveChangesAsync();

        
        var results = await service.GetIdeasByTopicAsync(topic1.Id);
        
        Assert.Single(results); 
        Assert.All(results, i => Assert.Equal(topic1.Id, i.TopicId));
    }
}