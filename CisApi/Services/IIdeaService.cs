using CisApi.DTOs.Requests;
using CisApi.DTOs.Responses;

namespace CisApi.Services;

public interface IIdeaService
{
    Task<IdeaResponse> CreateIdeaAsync(long topicId, CreateIdeaRequest request, string authorLogin);
    Task<IEnumerable<IdeaResponse>> GetIdeasByTopicAsync(long topicId);
}