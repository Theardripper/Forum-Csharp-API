using CisApi.Data;
using CisApi.DTOs;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using CisApi.Models;
using MongoDB.Driver;

namespace CisApi.Services;

public class TopicService : ITopicService
{
    private readonly MongoDbContext _context;

    public TopicService(MongoDbContext context) => _context = context;

    public async Task<TopicResponse> CreateTopicAsync(CreateTopicRequest request, string creatorLogin)
    {
        var lastTopic = await _context.Topics
            .Find(_ => true)
            .SortByDescending(t => t.Id)
            .FirstOrDefaultAsync();

        var topic = new Topic
        {
            Id          = (lastTopic?.Id ?? 0) + 1,
            Title       = request.Title,
            Description = request.Description,
            CreatorLogin = creatorLogin,
            CreatedAt   = DateTime.UtcNow
        };

        await _context.Topics.InsertOneAsync(topic);
        return await MapToResponseAsync(topic);
    }

    public async Task<PageResponse<TopicResponse>> GetTopicsAsync(int page, int size)
    {
        var total  = await _context.Topics.CountDocumentsAsync(_ => true);
        var topics = await _context.Topics
            .Find(_ => true)
            .SortByDescending(t => t.CreatedAt)
            .Skip(page * size)
            .Limit(size)
            .ToListAsync();

        var responses = new List<TopicResponse>();
        foreach (var t in topics)
            responses.Add(await MapToResponseAsync(t));

        return new PageResponse<TopicResponse>
        {
            Content       = responses,
            PageNumber    = page,
            PageSize      = size,
            TotalElements = total,
            TotalPages    = (int)Math.Ceiling((double)total / size),
            Last          = (page + 1) >= (int)Math.Ceiling((double)total / size)
        };
    }

    public async Task<TopicResponse> UpdateTopicAsync(long id, UpdateTopicRequest request, string userLogin)
    {
        var topic = await _context.Topics.Find(t => t.Id == id).FirstOrDefaultAsync()
                    ?? throw new Exception("Topic not found.");

        if (topic.CreatorLogin != userLogin)
            throw new UnauthorizedAccessException();

        var update = Builders<Topic>.Update
            .Set(t => t.Title, request.Title)
            .Set(t => t.Description, request.Description);

        await _context.Topics.UpdateOneAsync(t => t.Id == id, update);
        topic.Title       = request.Title;
        topic.Description = request.Description;
        return await MapToResponseAsync(topic);
    }

    public async Task DeleteTopicAsync(long id, string userLogin)
    {
        var topic = await _context.Topics.Find(t => t.Id == id).FirstOrDefaultAsync()
                    ?? throw new Exception("Topic not found.");

        if (topic.CreatorLogin != userLogin)
            throw new UnauthorizedAccessException();

        await _context.Topics.DeleteOneAsync(t => t.Id == id);
        await _context.Ideas.DeleteManyAsync(i => i.TopicId == id);
    }

    private async Task<TopicResponse> MapToResponseAsync(Topic topic)
    {
        var totalIdeas = await _context.Ideas.CountDocumentsAsync(i => i.TopicId == topic.Id);
        return new TopicResponse
        {
            Id          = topic.Id,
            Title       = topic.Title,
            Description = topic.Description,
            Creator     = topic.CreatorLogin,
            TotalIdeas  = (int)totalIdeas,
            CreatedAt   = topic.CreatedAt
        };
    }
}