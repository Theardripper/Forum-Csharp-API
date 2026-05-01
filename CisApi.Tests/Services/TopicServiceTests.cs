using CisApi.DTOs;
using CisApi.DTOs.Requests;
using CisApi.Models;
using CisApi.Services;
using CisApi.Tests.Helpers;
using MongoDB.Driver;

namespace CisApi.Tests.Services;

public class TopicServiceTests : IDisposable
{
    private readonly MongoDbTestHelper _helper;
    private readonly TopicService _service;

    public TopicServiceTests()
    {
        _helper  = new MongoDbTestHelper();
        _service = new TopicService(_helper.Context);
    }

    public void Dispose() => _helper.Dispose();

    // ------------------
    // CREATE
    // ------------------

    [Fact]
    public async Task CreateTopic_ShouldCreateSuccessfully()
    {
        var request = new CreateTopicRequest
        {
            Title       = "Test Topic",
            Description = "Test Description"
        };

        var result = await _service.CreateTopicAsync(request, "pedro.farias");

        Assert.NotNull(result);
        Assert.Equal("Test Topic",       result.Title);
        Assert.Equal("Test Description", result.Description);
        Assert.Equal("pedro.farias",     result.Creator);
        Assert.Equal(0,                  result.TotalIdeas);
    }

    [Fact]
    public async Task CreateTopic_ShouldPersist_InDatabase()
    {
        var request = new CreateTopicRequest
        {
            Title       = "Persisted Topic",
            Description = "Persisted Description"
        };

        await _service.CreateTopicAsync(request, "pedro.farias");

        var topicInDb = await _helper.Context.Topics
            .Find(_ => true)
            .FirstOrDefaultAsync();

        Assert.NotNull(topicInDb);
        Assert.Equal("Persisted Topic", topicInDb.Title);
    }

    [Fact]
    public async Task CreateTopic_ShouldAssociate_CreatorLogin()
    {
        var request = new CreateTopicRequest
        {
            Title       = "Topic",
            Description = "Description"
        };

        var result = await _service.CreateTopicAsync(request, "miguel.juan");

        Assert.Equal("miguel.juan", result.Creator);
    }

    // ------------------
    // LIST
    // ------------------

    [Fact]
    public async Task GetTopics_ShouldReturn_PaginatedList()
    {
        await _helper.Context.Topics.InsertManyAsync(new[]
        {
            new Topic { Id = 1, Title = "Topic 1", Description = "Desc 1", CreatorLogin = "user1" },
            new Topic { Id = 2, Title = "Topic 2", Description = "Desc 2", CreatorLogin = "user2" },
            new Topic { Id = 3, Title = "Topic 3", Description = "Desc 3", CreatorLogin = "user3" }
        });

        var result = await _service.GetTopicsAsync(page: 0, size: 2);

        Assert.Equal(2, result.Content.Count());
        Assert.Equal(3, result.TotalElements);
        Assert.Equal(2, result.TotalPages);
        Assert.False(result.Last);
    }

    [Fact]
    public async Task GetTopics_ShouldReturn_EmptyList_WhenNoTopics()
    {
        var result = await _service.GetTopicsAsync(page: 0, size: 10);

        Assert.Empty(result.Content);
        Assert.Equal(0, result.TotalElements);
    }

    [Fact]
    public async Task GetTopics_LastPage_ShouldReturn_LastTrue()
    {
        await _helper.Context.Topics.InsertManyAsync(new[]
        {
            new Topic { Id = 1, Title = "Topic 1", Description = "Desc 1", CreatorLogin = "user1" },
            new Topic { Id = 2, Title = "Topic 2", Description = "Desc 2", CreatorLogin = "user2" }
        });

        var result = await _service.GetTopicsAsync(page: 0, size: 10);

        Assert.True(result.Last);
    }

    // ------------------
    // UPDATE
    // ------------------

    [Fact]
    public async Task UpdateTopic_ShouldReturn_UpdatedTopic()
    {
        var topic = new Topic
        {
            Id           = 1,
            Title        = "Original Title",
            Description  = "Original Description",
            CreatorLogin = "pedro.farias"
        };
        await _helper.Context.Topics.InsertOneAsync(topic);

        var request = new UpdateTopicRequest
        {
            Title       = "Updated Title",
            Description = "Updated Description"
        };

        var result = await _service.UpdateTopicAsync(topic.Id, request, "pedro.farias");

        Assert.Equal("Updated Title",       result.Title);
        Assert.Equal("Updated Description", result.Description);
    }

    [Fact]
    public async Task UpdateTopic_ShouldThrow_WhenTopicNotFound()
    {
        var request = new UpdateTopicRequest
        {
            Title       = "Title",
            Description = "Description"
        };

        await Assert.ThrowsAsync<Exception>(() =>
            _service.UpdateTopicAsync(999, request, "pedro.farias"));
    }

    [Fact]
    public async Task UpdateTopic_ShouldThrow_WhenNotOwner()
    {
        var topic = new Topic
        {
            Id           = 1,
            Title        = "Title",
            Description  = "Description",
            CreatorLogin = "pedro.farias"
        };
        await _helper.Context.Topics.InsertOneAsync(topic);

        var request = new UpdateTopicRequest
        {
            Title       = "New Title",
            Description = "New Description"
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.UpdateTopicAsync(topic.Id, request, "outro.usuario"));
    }

    // ------------------
    // DELETE
    // ------------------

    [Fact]
    public async Task DeleteTopic_ShouldRemove_FromDatabase()
    {
        var topic = new Topic
        {
            Id           = 1,
            Title        = "Title",
            Description  = "Description",
            CreatorLogin = "pedro.farias"
        };
        await _helper.Context.Topics.InsertOneAsync(topic);

        await _service.DeleteTopicAsync(topic.Id, "pedro.farias");

        var topicInDb = await _helper.Context.Topics
            .Find(t => t.Id == topic.Id)
            .FirstOrDefaultAsync();

        Assert.Null(topicInDb);
    }

    [Fact]
    public async Task DeleteTopic_ShouldThrow_WhenTopicNotFound()
    {
        await Assert.ThrowsAsync<Exception>(() =>
            _service.DeleteTopicAsync(999, "pedro.farias"));
    }

    [Fact]
    public async Task DeleteTopic_ShouldThrow_WhenNotOwner()
    {
        var topic = new Topic
        {
            Id           = 1,
            Title        = "Title",
            Description  = "Description",
            CreatorLogin = "pedro.farias"
        };
        await _helper.Context.Topics.InsertOneAsync(topic);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.DeleteTopicAsync(topic.Id, "outro.usuario"));
    }
}