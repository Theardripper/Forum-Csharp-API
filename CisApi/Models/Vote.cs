using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CisApi.Models;

[Table("votes")]
public class Vote
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    
    [Required]
    [Column("idea_id")]
    public long IdeaId { get; set; }

    [Required]
    [Column("user_login")]
    [MaxLength(100)]
    public string UserLogin { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Idea Idea { get; set; } = null!;
}