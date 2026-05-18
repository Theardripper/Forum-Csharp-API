using CisApi.DTOs.Requests;
using CisApi.Models;
using CisApi.Services;
using CisApi.Tests.Helpers;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace CisApi.Tests.Services;

public class IdeaServiceTests : IDisposable
{
    private readonly MongoDbTestHelper _helper;
    private readonly IdeaService _service;

    public IdeaServiceTests()
    {
        _helper  = new MongoDbTestHelper();
        _service = new IdeaService(_helper.Context);
    }

    public void Dispose() => _helper.Dispose();

    [Fact]
    public async Task CreateIdeaAsync_ShouldSaveIdea_WhenDataIsValid()
    {
        var topic = new Topic
        {
            Id           = 1,
            Title        = "Tópico test",
            Description  = "Description test",
            CreatorLogin = "eduardo@jala.university"
        };
        await _helper.Context.Topics.InsertOneAsync(topic);

        var request = new CreateIdeaRequest { Content = "This is the main idea." };

        var result = await _service.CreateIdeaAsync(topic.Id, request, "aluno@jala.university");

        Assert.NotNull(result);
        Assert.Equal(request.Content,          result.Content);
        Assert.Equal("aluno@jala.university",  result.AuthorLogin);
        Assert.Equal(topic.Id,                 result.TopicId);

        var ideaInDb = await _helper.Context.Ideas
            .Find(i => i.Id == result.Id)
            .FirstOrDefaultAsync();
        Assert.NotNull(ideaInDb);
    }

    [Fact]
    public async Task CreateIdeaAsync_ShouldThrowException_WhenTopicDoesNotExist()
    {
        var request = new CreateIdeaRequest { Content = "Idea orphan" };

        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.CreateIdeaAsync(999, request, "eduardo"));

        Assert.Equal("Topic not found.", exception.Message);
    }

    [Fact]
    public async Task CreateIdeaAsync_ShouldWork_EvenWhenDatabaseHasCorruptedVotes()
    {
        // 1. Setup: valid topic
        var topic = new Topic { Id = 100, Title = "T", Description = "D", CreatorLogin = "L" };
        await _helper.Context.Topics.InsertOneAsync(topic);

        // 2. Setup: corrupted idea in database (votes is a number instead of an array)
        var ideasCollection = _helper.Context.Database.GetCollection<BsonDocument>("ideas");
        var corruptedIdea = new BsonDocument
        {
            { "_id", 50L },
            { "topic_id", 100L },
            { "content", "Corrupted idea" },
            { "author_login", "bad_user" },
            { "votes", 99999L } // Corrupted: long instead of array
        };
        await ideasCollection.InsertOneAsync(corruptedIdea);

        // 3. Action: create a new idea
        var request = new CreateIdeaRequest { Content = "This is a new valid idea." };
        var result = await _service.CreateIdeaAsync(topic.Id, request, "user@test.com");

        // 4. Assert: it should work because of projection and generate ID 51
        Assert.NotNull(result);
        Assert.Equal(51, result.Id);
        Assert.Equal(request.Content, result.Content);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_ShouldReturnOnlyIdeasFromSpecificTopic()
    {
        var topic1 = new Topic { Id = 1, Title = "T1", CreatorLogin = "L", Description = "D" };
        var topic2 = new Topic { Id = 2, Title = "T2", CreatorLogin = "L", Description = "D" };
        await _helper.Context.Topics.InsertManyAsync(new[] { topic1, topic2 });

        await _helper.Context.Ideas.InsertManyAsync(new[]
        {
            new Idea { Id = 1, TopicId = topic1.Id, Content = "Ideia T1", AuthorLogin = "A", Votes = new() },
            new Idea { Id = 2, TopicId = topic2.Id, Content = "Ideia T2", AuthorLogin = "A", Votes = new() }
        });

        var results = await _service.GetIdeasByTopicAsync(topic1.Id);

        Assert.Single(results);
        Assert.All(results, i => Assert.Equal(topic1.Id, i.TopicId));
    }
}
