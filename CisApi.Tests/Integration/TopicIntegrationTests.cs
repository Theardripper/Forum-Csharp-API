using System.Net;
using System.Net.Http.Json;
using CisApi.Data;
using CisApi.DTOs;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mongo2Go;
using MongoDB.Driver;
using Xunit;

namespace CisApi.Tests.Integration;

public class TopicIntegrationTests : IClassFixture<TopicIntegrationTests.CustomFactory>, IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly MongoDbContext _context;

    public TopicIntegrationTests(CustomFactory factory)
    {
        _client  = factory.CreateClient();
        _context = factory.Services.GetRequiredService<MongoDbContext>();
    }

    public async Task InitializeAsync()
    {
        // limpa dados antes de cada teste
        await _context.Topics.DeleteManyAsync(_ => true);
        await _context.Ideas.DeleteManyAsync(_ => true);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    // helpers ========================

    private HttpRequestMessage WithToken(HttpMethod method, string url)
    {
        var request = new HttpRequestMessage(method, url);
        // token gerado com a mesma secret do .env de testes
        // sub = "test@user.com", name = "testuser", exp longo
        request.Headers.Add("Authorization", $"Bearer {TestJwtHelper.GenerateToken()}");
        return request;
    }

    // POST /topics ========================

    [Fact]
    public async Task CreateTopic_ShouldReturn201_WhenDataIsValid()
    {
        var request = WithToken(HttpMethod.Post, "/topics");
        request.Content = JsonContent.Create(new CreateTopicRequest
        {
            Title       = "Integration Topic",
            Description = "Integration Description"
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<TopicResponse>();
        Assert.Equal("Integration Topic", body!.Title);
    }

    [Fact]
    public async Task CreateTopic_ShouldReturn401_WhenNoToken()
    {
        var response = await _client.PostAsJsonAsync("/topics", new CreateTopicRequest
        {
            Title       = "Topic",
            Description = "Description"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateTopic_ShouldReturn400_WhenBodyIsInvalid()
    {
        var request = WithToken(HttpMethod.Post, "/topics");
        request.Content = JsonContent.Create(new { Title = "" }); // description faltando

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    //  GET /topics ========================

    [Fact]
    public async Task GetTopics_ShouldReturn200_WithEmptyList()
    {
        var response = await _client.GetAsync("/topics");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PageResponse<TopicResponse>>();
        Assert.Equal(0, body!.TotalElements);
    }

    [Fact]
    public async Task GetTopics_ShouldReturn200_WithPaginatedList()
    {
        await _context.Topics.InsertManyAsync(new[]
        {
            new CisApi.Models.Topic { Id = 1, Title = "T1", Description = "D1", CreatorLogin = "u1" },
            new CisApi.Models.Topic { Id = 2, Title = "T2", Description = "D2", CreatorLogin = "u2" },
            new CisApi.Models.Topic { Id = 3, Title = "T3", Description = "D3", CreatorLogin = "u3" }
        });

        var response = await _client.GetAsync("/topics?page=0&size=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PageResponse<TopicResponse>>();
        Assert.Equal(2, body!.Content.Count());
        Assert.Equal(3, body.TotalElements);
    }

    [Fact]
    public async Task GetTopics_ShouldReturn200_LastPageTrue()
    {
        await _context.Topics.InsertManyAsync(new[]
        {
            new CisApi.Models.Topic { Id = 1, Title = "T1", Description = "D1", CreatorLogin = "u1" },
            new CisApi.Models.Topic { Id = 2, Title = "T2", Description = "D2", CreatorLogin = "u2" }
        });

        var response = await _client.GetAsync("/topics?page=0&size=10");
        var body = await response.Content.ReadFromJsonAsync<PageResponse<TopicResponse>>();

        Assert.True(body!.Last);
    }

    //  PUT /topics/{id} ========================

    [Fact]
    public async Task UpdateTopic_ShouldReturn200_WhenOwner()
    {
        await _context.Topics.InsertOneAsync(new CisApi.Models.Topic
        {
            Id = 1, Title = "Original", Description = "Desc",
            CreatorLogin = "testuser" // aqui é o msm do token
        });

        var request = WithToken(HttpMethod.Put, "/topics/1");
        request.Content = JsonContent.Create(new UpdateTopicRequest
        {
            Title       = "Updated",
            Description = "Updated Desc"
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<TopicResponse>();
        Assert.Equal("Updated", body!.Title);
    }

    [Fact]
    public async Task UpdateTopic_ShouldReturn403_WhenNotOwner()
    {
        await _context.Topics.InsertOneAsync(new CisApi.Models.Topic
        {
            Id = 1, Title = "Original", Description = "Desc",
            CreatorLogin = "outro.usuario" // dono diferente
        });

        var request = WithToken(HttpMethod.Put, "/topics/1");
        request.Content = JsonContent.Create(new UpdateTopicRequest
        {
            Title       = "Hack",
            Description = "Hack Desc"
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateTopic_ShouldReturn404_WhenNotFound()
    {
        var request = WithToken(HttpMethod.Put, "/topics/999");
        request.Content = JsonContent.Create(new UpdateTopicRequest
        {
            Title       = "Title",
            Description = "Desc"
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    //  DELETE /topics/{id} ========================

    [Fact]
    public async Task DeleteTopic_ShouldReturn204_WhenOwner()
    {
        await _context.Topics.InsertOneAsync(new CisApi.Models.Topic
        {
            Id = 1, Title = "T", Description = "D",
            CreatorLogin = "testuser"
        });

        var request = WithToken(HttpMethod.Delete, "/topics/1");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task DeleteTopic_ShouldReturn403_WhenNotOwner()
    {
        await _context.Topics.InsertOneAsync(new CisApi.Models.Topic
        {
            Id = 1, Title = "T", Description = "D",
            CreatorLogin = "outro.usuario"
        });

        var request = WithToken(HttpMethod.Delete, "/topics/1");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteTopic_ShouldReturn404_WhenNotFound()
    {
        var request = WithToken(HttpMethod.Delete, "/topics/999");
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    //  CustomFactory ========================

    public class CustomFactory : WebApplicationFactory<Program>, IDisposable
    {
        private readonly MongoDbRunner _runner = MongoDbRunner.Start();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                
                config.AddJsonFile("appsettings.Test.json", optional: false, reloadOnChange: false);
                
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt__SecretKey"] = "8f3k9sdf8s7df98s7df9s8df7s9df8s7df98sdf",
                    ["Jwt__Issuer"]    = "user-api",
                    ["MongoDB__ConnectionString"] = _runner.ConnectionString,
                    ["MongoDB__DatabaseName"]     = "integration_test"
                });
            });

            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(MongoDbContext));
                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddSingleton(new MongoDbContext(
                    _runner.ConnectionString,
                    "integration_test_" + Guid.NewGuid().ToString("N")[..8]
                ));
            });

            builder.UseEnvironment("Test");
        }

        public new void Dispose()
        {
            _runner.Dispose();
            base.Dispose();
        }
    }
}