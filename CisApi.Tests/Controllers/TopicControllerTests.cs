using System.Security.Claims;
using CisApi.Controllers;
using CisApi.DTOs;
using CisApi.DTOs.Requests; 
using CisApi.DTOs.Responses;
using CisApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CisApi.Tests.Controllers;

public class TopicControllerTests
{
    private Mock<ITopicService> _mockService = new();
    private Mock<IIdeaService> _mockIdeaService = new(); 

    private TopicController CreateController(string userLogin = "pedro.farias")
    {
       
        var controller = new TopicController(_mockService.Object, _mockIdeaService.Object);
        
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

    // Novo Teste para US 3.2 (Listar Ideias) 
    
    [Fact]
    public async Task GetIdeas_ShouldReturn_200Ok()
    {
        // Arrange
        long topicId = 1;
        var ideasResponse = new List<IdeaResponse> 
        { 
            new IdeaResponse { Id = 10, Content = "Ideia Teste", AuthorLogin = "eduardo" } 
        };
        
        _mockIdeaService
            .Setup(s => s.GetIdeasByTopicAsync(topicId))
            .ReturnsAsync(ideasResponse);

        var controller = CreateController();

        // Act
        var result = await controller.GetIdeas(topicId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<List<IdeaResponse>>(okResult.Value);
        Assert.Single(body);
        Assert.Equal("Ideia Teste", body[0].Content);
    }
}