using System.Net;
using System.Net.Http.Json;
using CisApi.Data;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;

namespace CisApi.Tests.Integration;

public class IdeaIntegrationTests : IClassFixture<TopicIntegrationTests.CustomFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly TopicIntegrationTests.CustomFactory _factory;

    public IdeaIntegrationTests(TopicIntegrationTests.CustomFactory factory)
    {
        _factory = factory;
        _client  = factory.CreateClient();
    }

    private MongoDbContext GetContext() =>
        _factory.Services.GetRequiredService<MongoDbContext>();

    public async Task InitializeAsync()
    {
        var ctx = GetContext();
        await ctx.Topics.DeleteManyAsync(Builders<CisApi.Models.Topic>.Filter.Empty);
        await ctx.Ideas.DeleteManyAsync(Builders<CisApi.Models.Idea>.Filter.Empty);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private HttpRequestMessage WithToken(HttpMethod method, string url)
    {
        var req = new HttpRequestMessage(method, url);
        req.Headers.Add("Authorization", $"Bearer {TestJwtHelper.GenerateToken()}");
        return req;
    }

    // === POST /topics/{id}/ideas =====================

    [Fact]
    public async Task CreateIdea_ShouldReturn201_WhenValid()
    {
        await GetContext().Topics.InsertOneAsync(new CisApi.Models.Topic
        {
            Id = 1, Title = "T", Description = "D", CreatorLogin = "testuser"
        });

        var request = WithToken(HttpMethod.Post, "/topics/1/ideas");
        request.Content = JsonContent.Create(new CreateIdeaRequest
        {
            Content = "This is a valid idea content."
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<IdeaResponse>();
        Assert.Equal("This is a valid idea content.", body!.Content);
    }

    [Fact]
    public async Task CreateIdea_ShouldReturn404_WhenTopicNotFound()
    {
        var request = WithToken(HttpMethod.Post, "/topics/999/ideas");
        request.Content = JsonContent.Create(new CreateIdeaRequest
        {
            Content = "This is a valid idea content."
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateIdea_ShouldReturn401_WhenNoToken()
    {
        var response = await _client.PostAsJsonAsync("/topics/1/ideas", new CreateIdeaRequest
        {
            Content = "This is a valid idea content."
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // == GET /topics/{id}/ideas ======================

    [Fact]
    public async Task GetIdeas_ShouldReturn200_WithIdeasList()
    {
        var ctx = GetContext();
        await ctx.Topics.InsertOneAsync(new CisApi.Models.Topic
        {
            Id = 1, Title = "T", Description = "D", CreatorLogin = "u"
        });
        await ctx.Ideas.InsertManyAsync(new[]
        {
            new CisApi.Models.Idea { Id = 1, TopicId = 1, Content = "Ideia 1", AuthorLogin = "u", Votes = new() },
            new CisApi.Models.Idea { Id = 2, TopicId = 1, Content = "Ideia 2", AuthorLogin = "u", Votes = new() }
        });

        var response = await _client.GetAsync("/topics/1/ideas");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<IdeaResponse>>();
        Assert.Equal(2, body!.Count);
    }

    [Fact]
    public async Task GetIdeas_ShouldReturn200_EmptyList_WhenNoIdeas()
    {
        await GetContext().Topics.InsertOneAsync(new CisApi.Models.Topic
        {
            Id = 1, Title = "T", Description = "D", CreatorLogin = "u"
        });

        var response = await _client.GetAsync("/topics/1/ideas");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<List<IdeaResponse>>();
        Assert.Empty(body!);
    }

    [Fact]
    public async Task GetIdeas_ShouldReturnOnlyIdeasFromTopic()
    {
        var ctx = GetContext();
        await ctx.Topics.InsertManyAsync(new[]
        {
            new CisApi.Models.Topic { Id = 1, Title = "T1", Description = "D", CreatorLogin = "u" },
            new CisApi.Models.Topic { Id = 2, Title = "T2", Description = "D", CreatorLogin = "u" }
        });
        await ctx.Ideas.InsertManyAsync(new[]
        {
            new CisApi.Models.Idea { Id = 1, TopicId = 1, Content = "Ideia T1", AuthorLogin = "u", Votes = new() },
            new CisApi.Models.Idea { Id = 2, TopicId = 2, Content = "Ideia T2", AuthorLogin = "u", Votes = new() }
        });

        var response = await _client.GetAsync("/topics/1/ideas");
        var body = await response.Content.ReadFromJsonAsync<List<IdeaResponse>>();

        Assert.Single(body!);
        Assert.All(body, i => Assert.Equal(1, i.TopicId));
    }

    // == POST /api/ideas/{id}/votes =======================

    [Fact]
    public async Task Vote_ShouldReturn200_WhenValid()
    {
        await GetContext().Ideas.InsertOneAsync(new CisApi.Models.Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u", Votes = new()
        });

        var request = WithToken(HttpMethod.Post, "/api/ideas/1/votes");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Vote_ShouldReturn400_WhenDuplicate()
    {
        await GetContext().Ideas.InsertOneAsync(new CisApi.Models.Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u",
            Votes = new() { new CisApi.Models.Vote { Id = 1, IdeaId = 1, UserLogin = "testuser" } }
        });

        var request = WithToken(HttpMethod.Post, "/api/ideas/1/votes");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Vote_ShouldReturn400_WhenIdeaNotFound()
    {
        var request = WithToken(HttpMethod.Post, "/api/ideas/999/votes");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // == DELETE /api/ideas/{id}/votes ========================

    [Fact]
    public async Task Unvote_ShouldReturn204_WhenValid()
    {
        await GetContext().Ideas.InsertOneAsync(new CisApi.Models.Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u",
            Votes = new() { new CisApi.Models.Vote { Id = 1, IdeaId = 1, UserLogin = "testuser" } }
        });

        var request = WithToken(HttpMethod.Delete, "/api/ideas/1/votes");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Unvote_ShouldReturn404_WhenVoteNotFound()
    {
        await GetContext().Ideas.InsertOneAsync(new CisApi.Models.Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u", Votes = new()
        });

        var request = WithToken(HttpMethod.Delete, "/api/ideas/1/votes");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Unvote_ShouldReturn404_WhenIdeaNotFound()
    {
        var request = WithToken(HttpMethod.Delete, "/api/ideas/999/votes");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}