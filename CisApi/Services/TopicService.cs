using CisApi.Data;
using CisApi.DTOs;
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
}