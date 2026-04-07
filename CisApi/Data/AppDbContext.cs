using Microsoft.EntityFrameworkCore;
using CisApi.Models;

namespace CisApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Topic> Topics { get; set; }
    public DbSet<Idea> Ideas { get; set; }
    public DbSet<Vote> Votes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aqui Topic para Ideas ( 1 para MUITOS)
        modelBuilder.Entity<Topic>()
            .HasMany(t => t.Ideas)
            .WithOne(i => i.Topic)
            .HasForeignKey(i => i.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Aqui Idea para VOTES ( 1 pra MUITOS)
        modelBuilder.Entity<Idea>()
            .HasMany(i => i.Votes)
            .WithOne(v => v.Idea)
            .HasForeignKey(v => v.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        // aqui garante voto unico por user e por idea
        modelBuilder.Entity<Vote>()
            .HasIndex(v => new { v.IdeaId, v.UserLogin })
            .IsUnique();
    }
}