using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CisApi.Models;

[Table("ideas")]
public class Idea
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    
    [Required]
    [Column("topic_id")]
    public long TopicId { get; set; }

    [Required] [Column("content")] 
    public string Content { get; set; } = string.Empty;

    [Required]
    [Column("author_login")]
    [MaxLength(100)]
    public string AuthorLogin { get; set; } = string.Empty;

    [Column("created_at")] 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Topic Topic { get; set; } = null!;
    
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();

    [NotMapped] 
    public int TotalVotes => Votes?.Count ?? 0;


}