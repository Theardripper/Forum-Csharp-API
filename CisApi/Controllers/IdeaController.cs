using CisApi.DTOs.Requests;
using CisApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CisApi.Controllers;

[ApiController]
[Route("ideas")]
public class IdeaController : ControllerBase
{
    private readonly IIdeaService _ideaService;

    public IdeaController(IIdeaService ideaService)
    {
        _ideaService = ideaService;
    }

    [HttpGet("/topics/{topicId}/ideas")] 
    public async Task<IActionResult> GetIdeas(long topicId)
    {
        var response = await _ideaService.GetIdeasByTopicAsync(topicId);
        return Ok(response);
    }

    [HttpPost("/topics/{topicId}/ideas")]
    [Authorize]
    public async Task<IActionResult> CreateIdea(long topicId, [FromBody] CreateIdeaRequest request)
    {
        var authorLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name ?? string.Empty;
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

    [HttpPut("{ideaId}")] 
    [Authorize]
    public async Task<IActionResult> UpdateIdea(long ideaId, [FromBody] CreateIdeaRequest request)
    {
        var userLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name;
        try
        {
            var response = await _ideaService.UpdateIdeaAsync(ideaId, request.Content, userLogin!);
            return Ok(response);
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }

    [HttpDelete("{ideaId}")] 
    [Authorize]
    public async Task<IActionResult> DeleteIdea(long ideaId)
    {
        var userLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name;
        try
        {
            await _ideaService.DeleteIdeaAsync(ideaId, userLogin!);
            return NoContent();
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (Exception ex) { return NotFound(ex.Message); }
    }
}