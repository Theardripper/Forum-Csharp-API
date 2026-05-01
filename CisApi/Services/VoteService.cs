using CisApi.Data;
using CisApi.Models;
using MongoDB.Driver;

namespace CisApi.Services;

public class VoteService : IVoteService
{
    private readonly MongoDbContext _context;

    public VoteService(MongoDbContext context) => _context = context;

    public async Task<bool> AddVoteAsync(long ideaId, string userLogin)
    {
        var idea = await _context.Ideas.Find(i => i.Id == ideaId).FirstOrDefaultAsync();
        if (idea == null) return false;

        var alreadyVoted = idea.Votes.Any(v => v.UserLogin == userLogin);
        if (alreadyVoted) return false;

        var lastId = idea.Votes.Any() ? idea.Votes.Max(v => v.Id) : 0;
        var vote = new Vote
        {
            Id        = lastId + 1,
            IdeaId    = ideaId,
            UserLogin = userLogin,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Ideas.UpdateOneAsync(
            i => i.Id == ideaId,
            Builders<Idea>.Update.Push(i => i.Votes, vote));

        return true;
    }

    public async Task<bool> RemoveVoteAsync(long ideaId, string userLogin)
    {
        var idea = await _context.Ideas.Find(i => i.Id == ideaId).FirstOrDefaultAsync();
        if (idea == null) return false;

        var vote = idea.Votes.FirstOrDefault(v => v.UserLogin == userLogin);
        if (vote == null) return false;

        await _context.Ideas.UpdateOneAsync(
            i => i.Id == ideaId,
            Builders<Idea>.Update.PullFilter(i => i.Votes, v => v.UserLogin == userLogin));

        return true;
    }
}