using CisApi.Data;
using CisApi.DTOs;
using CisApi.DTOs.Responses;
using CisApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CisApi.Services;

public class TopicService
{
    private readonly AppDbContext _context;

    public TopicService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TopicResponse> CreateAsync(CreateTopicRequest request, string creator)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            string.IsNullOrWhiteSpace(request.Description))
        {
            throw new ArgumentException("Title e Description são obrigatórios");
        }

        var topic = new Topic
        {
            Title = request.Title,
            Description = request.Description,
            CreatorLogin = creator
        };

        _context.Topics.Add(topic);
        await _context.SaveChangesAsync();

        return new TopicResponse
        {
            Id = topic.Id,
            Title = topic.Title,
            Description = topic.Description,
            Creator = topic.CreatorLogin,
            TotalIdeas = topic.TotalIdeas
        };
    }
}