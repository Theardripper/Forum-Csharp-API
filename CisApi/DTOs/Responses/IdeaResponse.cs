namespace CisApi.DTOs.Responses;

public class IdeaResponse
{
    public long Id { get; set; }
    public long TopicId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string AuthorLogin { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int TotalVotes { get; set; }
}