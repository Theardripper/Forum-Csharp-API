using CisApi.Data;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using CisApi.Models;
using MongoDB.Driver;

namespace CisApi.Services;

public class IdeaService : IIdeaService
{
    private readonly MongoDbContext _context;

    public IdeaService(MongoDbContext context) => _context = context;

    public async Task<IdeaResponse> CreateIdeaAsync(long topicId, CreateIdeaRequest request, string authorLogin)
    {
        var topicExists = await _context.Topics.Find(t => t.Id == topicId).AnyAsync();
        if (!topicExists) throw new Exception("Topic not found.");

        var last = await _context.Ideas
            .Find(_ => true)
            .Project(i => new { i.Id })
            .SortByDescending(i => i.Id)
            .FirstOrDefaultAsync();

        var idea = new Idea
        {
            Id          = (last?.Id ?? 0) + 1,
            TopicId     = topicId,
            Content     = request.Content,
            AuthorLogin = authorLogin,
            CreatedAt   = DateTime.UtcNow,
            Votes       = new List<Vote>()
        };

        await _context.Ideas.InsertOneAsync(idea);
        return MapToResponse(idea);
    }

    public async Task<IEnumerable<IdeaResponse>> GetIdeasByTopicAsync(long topicId)
    {
        var ideas = await _context.Ideas
            .Find(i => i.TopicId == topicId)
            .SortByDescending(i => i.CreatedAt)
            .ToListAsync();

        return ideas.Select(MapToResponse);
    }

    public async Task<IdeaResponse> UpdateIdeaAsync(long ideaId, string content, string userLogin)
    {
        var idea = await _context.Ideas.Find(i => i.Id == ideaId).FirstOrDefaultAsync()
                   ?? throw new Exception("Idea not found.");

        if (idea.AuthorLogin != userLogin)
            throw new UnauthorizedAccessException();

        await _context.Ideas.UpdateOneAsync(
            i => i.Id == ideaId,
            Builders<Idea>.Update.Set(i => i.Content, content));

        idea.Content = content;
        return MapToResponse(idea);
    }

    public async Task DeleteIdeaAsync(long ideaId, string userLogin)
    {
        var idea = await _context.Ideas.Find(i => i.Id == ideaId).FirstOrDefaultAsync()
                   ?? throw new Exception("Idea not found.");

        if (idea.AuthorLogin != userLogin)
            throw new UnauthorizedAccessException();

        await _context.Ideas.DeleteOneAsync(i => i.Id == ideaId);
    }

    private static IdeaResponse MapToResponse(Idea idea) => new()
    {
        Id          = idea.Id,
        TopicId     = idea.TopicId,
        Content     = idea.Content,
        AuthorLogin = idea.AuthorLogin,
        CreatedAt   = idea.CreatedAt,
        TotalVotes  = idea.TotalVotes
    };
}