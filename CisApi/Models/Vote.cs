using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MongoDB.Bson.Serialization.Attributes;

namespace CisApi.Models;

public class Vote
{
    [BsonElement("id")]
    public long Id { get; set; }

    [BsonElement("idea_id")]
    public long IdeaId { get; set; }

    [BsonElement("user_login")]
    public string UserLogin { get; set; } = string.Empty;

    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}