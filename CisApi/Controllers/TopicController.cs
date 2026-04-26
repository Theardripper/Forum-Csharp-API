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
    
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateTopic(long id, [FromBody] UpdateTopicRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name ?? string.Empty;
        try
        {
            var response = await _topicService.UpdateTopicAsync(id, request, userLogin);
            return Ok(response);
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteTopic(long id)
    {
        var userLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name ?? string.Empty;
        try
        {
            await _topicService.DeleteTopicAsync(id, userLogin);
            return NoContent();
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }
}