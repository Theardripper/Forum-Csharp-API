namespace CisSimulator.Models
{
    public class TopicResponse
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Creator { get; set; } = string.Empty;
        public int TotalIdeas { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class IdeaResponse
    {
        public long Id { get; set; }
        public long TopicId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string AuthorLogin { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int TotalVotes { get; set; }
    }

    public class PageResponse<T>
    {
        public List<T> Content { get; set; } = new();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public long TotalElements { get; set; }
        public int TotalPages { get; set; }
        public bool Last { get; set; }
    }
}
