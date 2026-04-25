using System.Security.Claims;
using CisApi.DTOs;
using CisApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CisApi.DTOs.Requests;

namespace CisApi.Controllers;

[ApiController]
[Route("topics")]
public class TopicController : ControllerBase
{
    private readonly ITopicService _topicService;
    private readonly IIdeaService _ideaService;

    public TopicController(ITopicService topicService, IIdeaService ideaService)
    {
        _topicService = topicService;
        _ideaService = ideaService;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateTopic([FromBody] CreateTopicRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var creatorLogin = User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        var response = await _topicService.CreateTopicAsync(request, creatorLogin);

        return CreatedAtAction(nameof(GetTopics), new { id = response.Id }, response);
    }

    [HttpGet]
    public async Task<IActionResult> GetTopics(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var response = await _topicService.GetTopicsAsync(page, size);
        return Ok(response);
    }
    
    [HttpPost("{topicId}/ideas")]
    [Authorize]
    public async Task<IActionResult> CreateIdea(long topicId, [FromBody] CreateIdeaRequest request)
    {
        var authorLogin = User.FindFirst("name")?.Value 
                          ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                          ?? string.Empty;

        try 
        {
            var response = await _ideaService.CreateIdeaAsync(topicId, request, authorLogin);
            return Created($"/topics/{topicId}/ideas/{response.Id}", response);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{topicId}/ideas")]
    public async Task<IActionResult> GetIdeas(long topicId)
    {
        var response = await _ideaService.GetIdeasByTopicAsync(topicId);
        return Ok(response);
    }

}