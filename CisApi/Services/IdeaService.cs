using CisApi.Data;
using CisApi.Models;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using Microsoft.EntityFrameworkCore;

namespace CisApi.Services;

public class IdeaService : IIdeaService
{
    private readonly AppDbContext _context;

    public IdeaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IdeaResponse> CreateIdeaAsync(long topicId, CreateIdeaRequest request, string authorLogin)
    {
        var topicExists = await _context.Topics.AnyAsync(t => t.Id == topicId);
        if (!topicExists) throw new Exception("Topic not found.");
        
        var idea = new Idea
        {
            TopicId = topicId,
            Content = request.Content,
            AuthorLogin = authorLogin,
            CreatedAt = DateTime.UtcNow
        };

        _context.Ideas.Add(idea);
        await _context.SaveChangesAsync();

        return MapToResponse(idea);
    }

    public async Task<IEnumerable<IdeaResponse>> GetIdeasByTopicAsync(long topicId)
    {
        var ideas = await _context.Ideas
            .Include(i => i.Votes)
            .Where(i => i.TopicId == topicId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return ideas.Select(MapToResponse);
    }

    private static IdeaResponse MapToResponse(Idea idea) => new()
    {
        Id = idea.Id,
        TopicId = idea.TopicId,
        Content = idea.Content,
        AuthorLogin = idea.AuthorLogin,
        CreatedAt = idea.CreatedAt,
        TotalVotes = idea.TotalVotes
    };
    
    public async Task<IdeaResponse> UpdateIdeaAsync(long ideaId, string content, string userLogin)
    {
        var idea = await _context.Ideas.FindAsync(ideaId);

        if (idea == null) throw new Exception("Idea not found.");
        
        if (idea.AuthorLogin != userLogin) 
            throw new UnauthorizedAccessException("You can only edit your own ideas.");

        idea.Content = content;
        await _context.SaveChangesAsync();
        return MapToResponse(idea);
    }

    public async Task DeleteIdeaAsync(long ideaId, string userLogin)
    {
        var idea = await _context.Ideas
            .Include(i => i.Votes) 
            .FirstOrDefaultAsync(i => i.Id == ideaId);

        if (idea == null) throw new Exception("Idea not found.");
        
        if (idea.AuthorLogin != userLogin) 
            throw new UnauthorizedAccessException("You can only delete your own ideas.");

        _context.Ideas.Remove(idea);
        await _context.SaveChangesAsync();
    }
}