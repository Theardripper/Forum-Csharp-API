using CisApi.Services;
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
    public async Task<IActionResult> Vote(long ideaId)
    {
        // Em um cenário real, pegaríamos o UserLogin do Token (User.Identity.Name)
        // Por enquanto, usaremos um placeholder ou você pode passar via Header/Body
        var userLogin = "usuario_logado";

        var result = await _voteService.AddVoteAsync(ideaId, userLogin);

        if (!result) return BadRequest("Voto já registrado ou ideia inválida.");
        return Ok("Voto computado com sucesso.");
    }

    [HttpDelete]
    public async Task<IActionResult> Unvote(long ideaId)
    {
        var userLogin = "usuario_logado";

        var result = await _voteService.RemoveVoteAsync(ideaId, userLogin);

        if (!result) return NotFound("Voto não encontrado.");
        return NoContent();
    }
}