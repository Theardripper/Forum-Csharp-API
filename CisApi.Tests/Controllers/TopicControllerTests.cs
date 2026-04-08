using System.Security.Claims;
using CisApi.Controllers;
using CisApi.DTOs;
using CisApi.DTOs.Responses;
using CisApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CisApi.Tests.Controllers;

public class TopicControllerTests
{
    private Mock<ITopicService> _mockService = new();

    private TopicController CreateController(string userLogin = "pedro.farias")
    {
        var controller = new TopicController(_mockService.Object);
        
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, userLogin)
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        return controller;
    }
    
    // POST /topics
    
    [Fact]
    public async Task CreateTopic_ShouldReturn_201Created()
    {
        // Arrange
        var request = new CreateTopicRequest
        {
            Title = "Test Topic",
            Description = "Test Description"
        };
        var response = new TopicResponse
        {
            Id = 1,
            Title = "Test Topic",
            Description = "Test Description",
            Creator = "pedro.farias",
            TotalIdeas = 0
        };
        _mockService
            .Setup(s => s.CreateTopicAsync(request, "pedro.farias"))
            .ReturnsAsync(response);

        var controller = CreateController();

        // Act
        var result = await controller.CreateTopic(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, createdResult.StatusCode);
        var body = Assert.IsType<TopicResponse>(createdResult.Value);
        Assert.Equal("Test Topic", body.Title);
        Assert.Equal("pedro.farias", body.Creator);
    }
    
    [Fact]
    public async Task CreateTopic_ShouldReturn_400_WhenModelInvalid()
    {
        // Arrange
        var controller = CreateController();
        controller.ModelState.AddModelError("Title", "Title is required");

        var request = new CreateTopicRequest { Title = "", Description = "" };

        // Act
        var result = await controller.CreateTopic(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }
    
    // GET /topics
    
    [Fact]
    public async Task GetTopics_ShouldReturn_200Ok()
    {
        // Arrange
        var pageResponse = new PageResponse<TopicResponse>
        {
            Content = new List<TopicResponse>
            {
                new TopicResponse { Id = 1, Title = "Topic 1", Creator = "user1" },
                new TopicResponse { Id = 2, Title = "Topic 2", Creator = "user2" }
            },
            TotalElements = 2,
            TotalPages = 1,
            Last = true
        };
        _mockService
            .Setup(s => s.GetTopicsAsync(0, 10))
            .ReturnsAsync(pageResponse);

        var controller = CreateController();

        // Act
        var result = await controller.GetTopics(0, 10);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        var body = Assert.IsType<PageResponse<TopicResponse>>(okResult.Value);
        Assert.Equal(2, body.TotalElements);
    }
}