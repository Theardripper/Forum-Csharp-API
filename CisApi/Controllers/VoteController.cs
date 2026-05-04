using CisApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CisApi.Controllers;

[ApiController]
[Route("api/ideas/{ideaId}/votes")]
public class VoteController : ControllerBase
{
    private readonly IVoteService _voteService;

    public VoteController(IVoteService voteService)
    {
        _voteService = voteService;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Vote(long ideaId)
    {
        var userLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name;
        if (string.IsNullOrEmpty(userLogin)) return Unauthorized();

        var result = await _voteService.AddVoteAsync(ideaId, userLogin);
        if (!result) return BadRequest("Voto já registrado ou ideia inválida.");
        return Ok("Voto computado com sucesso.");
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> Unvote(long ideaId)
    {
        var userLogin = User.FindFirst("name")?.Value ?? User.Identity?.Name;
        if (string.IsNullOrEmpty(userLogin)) return Unauthorized();

        var result = await _voteService.RemoveVoteAsync(ideaId, userLogin);
        if (!result) return NotFound("Voto não encontrado.");
        return NoContent();
    }
}