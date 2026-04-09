using CisApi.DTOs;
using CisApi.DTOs.Responses;

namespace CisApi.Services;

public interface ITopicService
{
    Task<TopicResponse> CreateTopicAsync(CreateTopicRequest request, string creatorLogin);
    Task<PageResponse<TopicResponse>> GetTopicsAsync(int page, int size);
}