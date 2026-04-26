using System.Security.Claims;
using CisApi.Controllers;
using CisApi.DTOs;
using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;
using CisApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

public class TopicControllerTests
{
    private Mock<ITopicService> _mockService = new();

    private TopicController CreateController(string userLogin = "pedro.farias")
    {
        
        var controller = new TopicController(_mockService.Object);
        
        var claims = new List<Claim>
        {
            new Claim("name", userLogin) 
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };

        return controller;
    }

    [Fact]
    public async Task CreateTopic_ShouldReturn_201Created()
    {
        var request = new CreateTopicRequest { Title = "Test Topic", Description = "Test Description" };
        var response = new TopicResponse { Id = 1, Title = "Test Topic", Creator = "pedro.farias" };
        
        _mockService.Setup(s => s.CreateTopicAsync(request, "pedro.farias")).ReturnsAsync(response);

        var controller = CreateController();
        var result = await controller.CreateTopic(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, createdResult.StatusCode);
    }

    [Fact]
    public async Task GetTopics_ShouldReturn_200Ok()
    {
        var pageResponse = new PageResponse<TopicResponse> { TotalElements = 2 };
        _mockService.Setup(s => s.GetTopicsAsync(0, 10)).ReturnsAsync(pageResponse);

        var controller = CreateController();
        var result = await controller.GetTopics(0, 10);

        Assert.IsType<OkObjectResult>(result);
    }
    
    [Fact]
    public async Task UpdateTopic_ShouldReturn_200Ok()
    {
        // Arrange
        var request = new UpdateTopicRequest { Title = "Updated Title", Description = "Updated Description" };
        var response = new TopicResponse { Id = 1, Title = "Updated Title", Description = "Updated Description", Creator = "pedro.farias" };
    
        _mockService
            .Setup(s => s.UpdateTopicAsync(1, request, "pedro.farias"))
            .ReturnsAsync(response);

        var controller = CreateController();

        // Act
        var result = await controller.UpdateTopic(1, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        var body = Assert.IsType<TopicResponse>(okResult.Value);
        Assert.Equal("Updated Title", body.Title);
    }

    [Fact]
    public async Task UpdateTopic_ShouldReturn_404_WhenTopicNotFound()
    {
        // Arrange
        var request = new UpdateTopicRequest { Title = "Title", Description = "Description" };
    
        _mockService
            .Setup(s => s.UpdateTopicAsync(999, request, "pedro.farias"))
            .ThrowsAsync(new Exception("Topic not found."));

        var controller = CreateController();

        // Act
        var result = await controller.UpdateTopic(999, request);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTopic_ShouldReturn_403_WhenNotOwner()
    {
        // Arrange
        var request = new UpdateTopicRequest { Title = "Title", Description = "Description" };
    
        _mockService
            .Setup(s => s.UpdateTopicAsync(1, request, "pedro.farias"))
            .ThrowsAsync(new UnauthorizedAccessException());

        var controller = CreateController();

        // Act
        var result = await controller.UpdateTopic(1, request);

        // Assert
        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task DeleteTopic_ShouldReturn_204NoContent()
    {
        // Arrange
        _mockService
            .Setup(s => s.DeleteTopicAsync(1, "pedro.farias"))
            .Returns(Task.CompletedTask);

        var controller = CreateController();

        // Act
        var result = await controller.DeleteTopic(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteTopic_ShouldReturn_404_WhenTopicNotFound()
    {
        // Arrange
        _mockService
            .Setup(s => s.DeleteTopicAsync(999, "pedro.farias"))
            .ThrowsAsync(new Exception("Topic not found."));

        var controller = CreateController();

        // Act
        var result = await controller.DeleteTopic(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task DeleteTopic_ShouldReturn_403_WhenNotOwner()
    {
        // Arrange
        _mockService
            .Setup(s => s.DeleteTopicAsync(1, "pedro.farias"))
            .ThrowsAsync(new UnauthorizedAccessException());

        var controller = CreateController();

        // Act
        var result = await controller.DeleteTopic(1);

        // Assert
        Assert.IsType<ForbidResult>(result);
    }
    
}