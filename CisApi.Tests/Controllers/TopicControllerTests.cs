using System.Security.Claims;
using CisApi.Controllers;
using CisApi.DTOs;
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
    
}