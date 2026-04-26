using CisApi.Data;
using CisApi.DTOs;
using CisApi.DTOs.Requests;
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
        
    [Fact]
    public async Task UpdateTopic_ShouldReturn_UpdatedTopic()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);

        var topic = new Topic
        {   
            Title = "Original Title",
            Description = "Original Description",
            CreatorLogin = "pedro.farias"
        };
        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        var request = new UpdateTopicRequest
        {
            Title = "Updated Title",
            Description = "Updated Description"
        };

        // Act
        var result = await service.UpdateTopicAsync(topic.Id, request, "pedro.farias");

        // Assert
        Assert.Equal("Updated Title", result.Title);
        Assert.Equal("Updated Description", result.Description);
    }

    [Fact]
    public async Task UpdateTopic_ShouldThrow_WhenTopicNotFound()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);
        var request = new UpdateTopicRequest { Title = "Title", Description = "Description" };

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() =>
            service.UpdateTopicAsync(999, request, "pedro.farias"));
    }

    [Fact]
    public async Task UpdateTopic_ShouldThrow_WhenNotOwner()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);

        var topic = new Topic
        {
            Title = "Title",
            Description = "Description",
            CreatorLogin = "pedro.farias"
        };
        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        var request = new UpdateTopicRequest { Title = "New Title", Description = "New Description" };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.UpdateTopicAsync(topic.Id, request, "outro.usuario"));
    }

    [Fact]
    public async Task DeleteTopic_ShouldRemove_FromDatabase()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);

        var topic = new Topic
        {
            Title = "Title",
            Description = "Description",
            CreatorLogin = "pedro.farias"
        };
        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        // Act
        await service.DeleteTopicAsync(topic.Id, "pedro.farias");

        // Assert
        var topicInDb = await context.Topics.FindAsync(topic.Id);
        Assert.Null(topicInDb);
    }

    [Fact]
    public async Task DeleteTopic_ShouldThrow_WhenTopicNotFound()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() =>
            service.DeleteTopicAsync(999, "pedro.farias"));
    }

    [Fact]
    public async Task DeleteTopic_ShouldThrow_WhenNotOwner()
    {
    // Arrange
        var context = CreateInMemoryContext();
        var service = new TopicService(context);

        var topic = new Topic
        {
            Title = "Title",
            Description = "Description",
            CreatorLogin = "pedro.farias"
        };
        context.Topics.Add(topic);
        await context.SaveChangesAsync();

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.DeleteTopicAsync(topic.Id, "outro.usuario"));
    }
}