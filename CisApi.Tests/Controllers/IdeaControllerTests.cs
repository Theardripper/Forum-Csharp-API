using System.Security.Claims;
using CisApi.Controllers;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using CisApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CisApi.Tests.Controllers;

public class IdeaControllerTests
{
    private readonly Mock<IIdeaService> _mockService = new();

    private IdeaController CreateController(string userLogin = "pedro.farias")
    {
        var controller = new IdeaController(_mockService.Object);
        var claims = new List<Claim> { new("name", userLogin) };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    // ==== GET /topics/{topicId}/ideas ===========================

    [Fact]
    public async Task GetIdeas_ShouldReturn200_WithList()
    {
        var ideas = new List<IdeaResponse>
        {
            new() { Id = 1, TopicId = 1, Content = "Ideia 1", AuthorLogin = "pedro.farias" },
            new() { Id = 2, TopicId = 1, Content = "Ideia 2", AuthorLogin = "pedro.farias" }
        };
        _mockService.Setup(s => s.GetIdeasByTopicAsync(1)).ReturnsAsync(ideas);

        var result = await CreateController().GetIdeas(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, ok.StatusCode);
    }

    [Fact]
    public async Task GetIdeas_ShouldReturn200_WithEmptyList()
    {
        _mockService.Setup(s => s.GetIdeasByTopicAsync(1))
            .ReturnsAsync(new List<IdeaResponse>());

        var result = await CreateController().GetIdeas(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsAssignableFrom<IEnumerable<IdeaResponse>>(ok.Value);
        Assert.Empty(body);
    }

    [Fact]
    public async Task GetIdeas_ShouldReturn200_FilteredByTopic()
    {
        var ideas = new List<IdeaResponse>
        {
            new() { Id = 1, TopicId = 2, Content = "Ideia", AuthorLogin = "u" }
        };
        _mockService.Setup(s => s.GetIdeasByTopicAsync(2)).ReturnsAsync(ideas);

        var result = await CreateController().GetIdeas(2);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsAssignableFrom<IEnumerable<IdeaResponse>>(ok.Value);
        Assert.All(body, i => Assert.Equal(2, i.TopicId));
    }

    // === POST /topics/{topicId}/ideas ===========================

    [Fact]
    public async Task CreateIdea_ShouldReturn201_WhenValid()
    {
        var request  = new CreateIdeaRequest { Content = "Valid idea content here." };
        var response = new IdeaResponse { Id = 1, TopicId = 1, Content = request.Content };

        _mockService.Setup(s => s.CreateIdeaAsync(1, request, "pedro.farias"))
            .ReturnsAsync(response);

        var result = await CreateController().CreateIdea(1, request);

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task CreateIdea_ShouldReturn404_WhenTopicNotFound()
    {
        var request = new CreateIdeaRequest { Content = "Valid idea content here." };
        _mockService.Setup(s => s.CreateIdeaAsync(999, request, "pedro.farias"))
            .ThrowsAsync(new Exception("Topic not found."));

        var result = await CreateController().CreateIdea(999, request);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task CreateIdea_ShouldReturn404_OnGenericException()
    {
        var request = new CreateIdeaRequest { Content = "Valid idea content here." };
        _mockService.Setup(s => s.CreateIdeaAsync(1, request, "pedro.farias"))
            .ThrowsAsync(new Exception("Unexpected error."));

        var result = await CreateController().CreateIdea(1, request);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ==== PUT /ideas/{ideaId} ===========================

    [Fact]
    public async Task UpdateIdea_ShouldReturn200_WhenOwner()
    {
        var request  = new CreateIdeaRequest { Content = "Updated content here." };
        var response = new IdeaResponse { Id = 1, Content = request.Content };

        _mockService.Setup(s => s.UpdateIdeaAsync(1, request.Content, "pedro.farias"))
            .ReturnsAsync(response);

        var result = await CreateController().UpdateIdea(1, request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, ok.StatusCode);
    }

    [Fact]
    public async Task UpdateIdea_ShouldReturn403_WhenNotOwner()
    {
        var request = new CreateIdeaRequest { Content = "Updated content here." };
        _mockService.Setup(s => s.UpdateIdeaAsync(1, request.Content, "pedro.farias"))
            .ThrowsAsync(new UnauthorizedAccessException());

        var result = await CreateController().UpdateIdea(1, request);

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task UpdateIdea_ShouldReturn404_WhenNotFound()
    {
        var request = new CreateIdeaRequest { Content = "Updated content here." };
        _mockService.Setup(s => s.UpdateIdeaAsync(999, request.Content, "pedro.farias"))
            .ThrowsAsync(new Exception("Idea not found."));

        var result = await CreateController().UpdateIdea(999, request);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ====== DELETE /ideas/{ideaId} ===========================

    [Fact]
    public async Task DeleteIdea_ShouldReturn204_WhenOwner()
    {
        _mockService.Setup(s => s.DeleteIdeaAsync(1, "pedro.farias"))
            .Returns(Task.CompletedTask);

        var result = await CreateController().DeleteIdea(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteIdea_ShouldReturn403_WhenNotOwner()
    {
        _mockService.Setup(s => s.DeleteIdeaAsync(1, "pedro.farias"))
            .ThrowsAsync(new UnauthorizedAccessException());

        var result = await CreateController().DeleteIdea(1);

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task DeleteIdea_ShouldReturn404_WhenNotFound()
    {
        _mockService.Setup(s => s.DeleteIdeaAsync(999, "pedro.farias"))
            .ThrowsAsync(new Exception("Idea not found."));

        var result = await CreateController().DeleteIdea(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}