using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CisApi.Models;

[Table("topics")]
public class Topic
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [Column("title")]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column("creator_login")]
    [MaxLength(100)]
    public string CreatorLogin { get; set; } = string.Empty;

    [Column("created_at")] 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Idea> Ideas { get; set; } = new List<Idea>();

    [NotMapped] 
    public int TotalIdeas => Ideas?.Count ?? 0;

}