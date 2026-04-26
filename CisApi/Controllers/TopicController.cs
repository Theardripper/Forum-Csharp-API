using System.Security.Claims;
using CisApi.DTOs;
using CisApi.DTOs.Requests;
using CisApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CisApi.Controllers;

[ApiController]
[Route("topics")]
public class TopicController : ControllerBase
{
    private readonly ITopicService _topicService;

    public TopicController(ITopicService topicService)
    {
        _topicService = topicService;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateTopic([FromBody] CreateTopicRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var creatorLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name ?? string.Empty;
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
}