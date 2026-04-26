using CisApi.Data;
using CisApi.DTOs;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using CisApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CisApi.Services;

public class TopicService : ITopicService
{
    private readonly AppDbContext _context;

    public TopicService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TopicResponse> CreateTopicAsync(CreateTopicRequest request, string creatorLogin)
    {
        var topic = new Topic
        {
            Title = request.Title,
            Description = request.Description,
            CreatorLogin = creatorLogin,
            CreatedAt = DateTime.UtcNow
        };

        _context.Topics.Add(topic);
        await _context.SaveChangesAsync();

        return MapToResponse(topic);
    }

    public async Task<PageResponse<TopicResponse>> GetTopicsAsync(int page, int size)
    {
        var totalElements = await _context.Topics.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalElements / size);

        var topics = await _context.Topics
            .Include(t => t.Ideas)
            .OrderByDescending(t => t.CreatedAt)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return new PageResponse<TopicResponse>
        {
            Content = topics.Select(MapToResponse),
            PageNumber = page,
            PageSize = size,
            TotalElements = totalElements,
            TotalPages = totalPages,
            Last = (page + 1) >= totalPages
        };
    }

    private static TopicResponse MapToResponse(Topic topic) => new()
    {
        Id = topic.Id,
        Title = topic.Title,
        Description = topic.Description,
        Creator = topic.CreatorLogin,
        TotalIdeas = topic.Ideas?.Count ?? 0,
        CreatedAt = topic.CreatedAt
    };
    
    public async Task<TopicResponse> UpdateTopicAsync(long id, UpdateTopicRequest request, string userLogin)
    {
        var topic = await _context.Topics
            .Include(t => t.Ideas)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (topic == null)
            throw new Exception("Topic not found.");

        if (topic.CreatorLogin != userLogin)
            throw new UnauthorizedAccessException("You can only edit your own topics.");

        topic.Title = request.Title;
        topic.Description = request.Description;

        await _context.SaveChangesAsync();

        return MapToResponse(topic);
    }

    public async Task DeleteTopicAsync(long id, string userLogin)
    {
        var topic = await _context.Topics
            .Include(t => t.Ideas)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (topic == null)
            throw new Exception("Topic not found.");

        if (topic.CreatorLogin != userLogin)
            throw new UnauthorizedAccessException("You can only delete your own topics.");

        _context.Topics.Remove(topic);
        await _context.SaveChangesAsync();
    }
}