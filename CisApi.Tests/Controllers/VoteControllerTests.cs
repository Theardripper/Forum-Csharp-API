using System.Security.Claims;
using CisApi.Controllers;
using CisApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CisApi.Tests.Controllers;

public class VoteControllerTests
{
    private readonly Mock<IVoteService> _mockService = new();

    private VoteController CreateController(string userLogin = "pedro.farias")
    {
        var controller = new VoteController(_mockService.Object);
        var claims     = new List<Claim> { new("name", userLogin) };
        var identity   = new ClaimsIdentity(claims, "TestAuth");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    // === POST /api/ideas/{ideaId}/votes =========================

    [Fact]
    public async Task Vote_ShouldReturn200_WhenValid()
    {
        _mockService.Setup(s => s.AddVoteAsync(1, "pedro.farias")).ReturnsAsync(true);

        var result = await CreateController().Vote(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Vote_ShouldReturn400_WhenAlreadyVoted()
    {
        _mockService.Setup(s => s.AddVoteAsync(1, "pedro.farias")).ReturnsAsync(false);

        var result = await CreateController().Vote(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Vote_ShouldReturn400_WhenIdeaNotFound()
    {
        _mockService.Setup(s => s.AddVoteAsync(999, "pedro.farias")).ReturnsAsync(false);

        var result = await CreateController().Vote(999);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // === DELETE /api/ideas/{ideaId}/votes =========================

    [Fact]
    public async Task Unvote_ShouldReturn204_WhenValid()
    {
        _mockService.Setup(s => s.RemoveVoteAsync(1, "pedro.farias")).ReturnsAsync(true);

        var result = await CreateController().Unvote(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Unvote_ShouldReturn404_WhenVoteNotFound()
    {
        _mockService.Setup(s => s.RemoveVoteAsync(1, "pedro.farias")).ReturnsAsync(false);

        var result = await CreateController().Unvote(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Unvote_ShouldReturn404_WhenIdeaNotFound()
    {
        _mockService.Setup(s => s.RemoveVoteAsync(999, "pedro.farias")).ReturnsAsync(false);

        var result = await CreateController().Unvote(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}