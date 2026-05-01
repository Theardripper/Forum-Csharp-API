using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CisApi.Models;

public class Idea
{
    [BsonId]
    [BsonRepresentation(BsonType.Int64)]
    public long Id { get; set; }

    [BsonElement("topic_id")]
    public long TopicId { get; set; }

    [BsonElement("content")]
    public string Content { get; set; } = string.Empty;

    [BsonElement("author_login")]
    public string AuthorLogin { get; set; } = string.Empty;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [BsonElement("votes")]
    public List<Vote> Votes { get; set; } = new();

    [BsonIgnore]
    public int TotalVotes => Votes?.Count ?? 0;
}