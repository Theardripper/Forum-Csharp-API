using CisApi.Data;
using CisApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CisApi.Services;

public class VoteService : IVoteService
{
    private readonly AppDbContext _context;

    public VoteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AddVoteAsync(long ideaId, string userLogin)
    {
        // Regra: Um usuário só pode votar uma vez por ideia
        var existingVote = await _context.Votes
            .AnyAsync(v => v.IdeaId == ideaId && v.UserLogin == userLogin);

        if (existingVote) return false;

        var vote = new Vote
        {
            IdeaId = ideaId,
            UserLogin = userLogin,
            CreatedAt = DateTime.UtcNow
        };

        _context.Votes.Add(vote);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveVoteAsync(long ideaId, string userLogin)
    {
        var vote = await _context.Votes
            .FirstOrDefaultAsync(v => v.IdeaId == ideaId && v.UserLogin == userLogin);

        if (vote == null) return false;

        _context.Votes.Remove(vote);
        await _context.SaveChangesAsync();
        return true;
    }
}