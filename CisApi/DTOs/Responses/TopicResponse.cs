namespace CisApi.DTOs.Responses;

public class TopicResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Creator { get; set; } = string.Empty;
    public int TotalIdeas { get; set; }
    public DateTime CreatedAt { get; set; }
}