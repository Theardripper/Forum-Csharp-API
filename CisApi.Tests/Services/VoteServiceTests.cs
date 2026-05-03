using CisApi.Models;
using CisApi.Services;
using CisApi.Tests.Helpers;
using MongoDB.Driver;
using Xunit;

namespace CisApi.Tests.Services;

public class VoteServiceTests : IDisposable
{
    private readonly MongoDbTestHelper _helper;
    private readonly VoteService _service;

    public VoteServiceTests()
    {
        _helper  = new MongoDbTestHelper();
        _service = new VoteService(_helper.Context);
    }

    public void Dispose() => _helper.Dispose();

    // ====== AddVote ===================================

    [Fact]
    public async Task AddVote_ShouldReturnTrue_WhenValid()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u", Votes = new()
        });

        var result = await _service.AddVoteAsync(1, "pedro.farias");

        Assert.True(result);
    }

    [Fact]
    public async Task AddVote_ShouldPersistVote_InIdea()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u", Votes = new()
        });

        await _service.AddVoteAsync(1, "pedro.farias");

        var idea = await _helper.Context.Ideas
            .Find(i => i.Id == 1)
            .FirstOrDefaultAsync();

        Assert.Single(idea.Votes);
        Assert.Equal("pedro.farias", idea.Votes[0].UserLogin);
    }

    [Fact]
    public async Task AddVote_ShouldReturnFalse_WhenIdeaNotFound()
    {
        var result = await _service.AddVoteAsync(999, "pedro.farias");

        Assert.False(result);
    }

    [Fact]
    public async Task AddVote_ShouldReturnFalse_WhenAlreadyVoted()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u",
            Votes = new() { new Vote { Id = 1, IdeaId = 1, UserLogin = "pedro.farias" } }
        });

        var result = await _service.AddVoteAsync(1, "pedro.farias");

        Assert.False(result);
    }

    [Fact]
    public async Task AddVote_ShouldAllowDifferentUsers_ToVoteSameIdea()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u",
            Votes = new() { new Vote { Id = 1, IdeaId = 1, UserLogin = "pedro.farias" } }
        });

        var result = await _service.AddVoteAsync(1, "miguel.juan");

        Assert.True(result);

        var idea = await _helper.Context.Ideas.Find(i => i.Id == 1).FirstOrDefaultAsync();
        Assert.Equal(2, idea.Votes.Count);
    }

    // === RemoveVote ===================================

    [Fact]
    public async Task RemoveVote_ShouldReturnTrue_WhenValid()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u",
            Votes = new() { new Vote { Id = 1, IdeaId = 1, UserLogin = "pedro.farias" } }
        });

        var result = await _service.RemoveVoteAsync(1, "pedro.farias");

        Assert.True(result);
    }

    [Fact]
    public async Task RemoveVote_ShouldRemoveVote_FromIdea()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u",
            Votes = new() { new Vote { Id = 1, IdeaId = 1, UserLogin = "pedro.farias" } }
        });

        await _service.RemoveVoteAsync(1, "pedro.farias");

        var idea = await _helper.Context.Ideas.Find(i => i.Id == 1).FirstOrDefaultAsync();
        Assert.Empty(idea.Votes);
    }

    [Fact]
    public async Task RemoveVote_ShouldReturnFalse_WhenIdeaNotFound()
    {
        var result = await _service.RemoveVoteAsync(999, "pedro.farias");

        Assert.False(result);
    }

    [Fact]
    public async Task RemoveVote_ShouldReturnFalse_WhenVoteNotFound()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u", Votes = new()
        });

        var result = await _service.RemoveVoteAsync(1, "pedro.farias");

        Assert.False(result);
    }

    [Fact]
    public async Task RemoveVote_ShouldOnlyRemoveCorrectUser_Vote()
    {
        await _helper.Context.Ideas.InsertOneAsync(new Idea
        {
            Id = 1, TopicId = 1, Content = "Ideia", AuthorLogin = "u",
            Votes = new()
            {
                new Vote { Id = 1, IdeaId = 1, UserLogin = "pedro.farias" },
                new Vote { Id = 2, IdeaId = 1, UserLogin = "miguel.juan" }
            }
        });

        await _service.RemoveVoteAsync(1, "pedro.farias");

        var idea = await _helper.Context.Ideas.Find(i => i.Id == 1).FirstOrDefaultAsync();
        Assert.Single(idea.Votes);
        Assert.Equal("miguel.juan", idea.Votes[0].UserLogin);
    }
}