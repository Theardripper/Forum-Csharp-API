using CisApi.Data;
using CisApi.DTOs;
using CisApi.Models;
using CisApi.Services;
using Microsoft.EntityFrameworkCore;

namespace CisApi.Tests.Services;

public class TopicServiceTests
{
    
    private AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
    // ------------------
    // CREATE
    //-------------------
    [Fact]
    public async Task CreateTopic_ShouldCreateSuccessfully()
    {
        
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);
        var request = new CreateTopicRequest
        {
            Title = "Test Topic",
            Description = "Test Description"
        };

        // Act
        var result = await service.CreateTopicAsync(request, "pedro.farias");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Topic", result.Title);
        Assert.Equal("Test Description", result.Description);
        Assert.Equal("pedro.farias", result.Creator);
        Assert.Equal(0, result.TotalIdeas);
    }
    
    [Fact]
    public async Task CreateTopic_ShouldPersist_InDatabase()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);
        var request = new CreateTopicRequest
        {
            Title = "Persisted Topic",
            Description = "Persisted Description"
        };

        // Act
        await service.CreateTopicAsync(request, "pedro.farias");

        // Assert
        var topicInDb = await context.Topics.FirstOrDefaultAsync();
        Assert.NotNull(topicInDb);
        Assert.Equal("Persisted Topic", topicInDb.Title);
    }
    
    [Fact]
    public async Task CreateTopic_ShouldAssociate_CreatorLogin()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);
        var request = new CreateTopicRequest
        {
            Title = "Topic",
            Description = "Description"
        };

        // Act
        var result = await service.CreateTopicAsync(request, "miguel.juan");

        // Assert
        Assert.Equal("miguel.juan", result.Creator);
    }

    // List
    [Fact]
    public async Task GetTopics_ShouldReturn_PaginatedList()
    {
        // Arrange
        var context = CreateInMemoryContext();
        context.Topics.AddRange(
            new Topic { Title = "Topic 1", Description = "Desc 1", CreatorLogin = "user1" },
            new Topic { Title = "Topic 2", Description = "Desc 2", CreatorLogin = "user2" },
            new Topic { Title = "Topic 3", Description = "Desc 3", CreatorLogin = "user3" }
        );
        await context.SaveChangesAsync();

        var service = new TopicService(context);

        // Act
        var result = await service.GetTopicsAsync(page: 0, size: 2);

        // Assert
        Assert.Equal(2, result.Content.Count());
        Assert.Equal(3, result.TotalElements);
        Assert.Equal(2, result.TotalPages);
        Assert.False(result.Last);
    }

    [Fact]
    public async Task GetTopics_ShouldReturn_EmptyList_WhenNoTopics()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);

        // Act
        var result = await service.GetTopicsAsync(page: 0, size: 10);

        // Assert
        Assert.Empty(result.Content);
        Assert.Equal(0, result.TotalElements);
    }

    [Fact]
    public async Task GetTopics_LastPage_ShouldReturn_LastTrue()
    {
        // Arrange
        var context = CreateInMemoryContext();
        context.Topics.AddRange(
            new Topic { Title = "Topic 1", Description = "Desc 1", CreatorLogin = "user1" },
            new Topic { Title = "Topic 2", Description = "Desc 2", CreatorLogin = "user2" }
        );
        await context.SaveChangesAsync();

        var service = new TopicService(context);

        // Act
        var result = await service.GetTopicsAsync(page: 0, size: 10);

        // Assert
        Assert.True(result.Last);
    }
}