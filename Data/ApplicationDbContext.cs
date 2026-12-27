using Microsoft.EntityFrameworkCore;
using KrikbuzzLive.API.Model;

namespace KrikbuzzLive.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Ball> Balls { get; set; }
        public DbSet<Prediction> Predictions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ball>()
                .HasIndex(b => new { b.MatchId, b.Seq })
                .IsUnique();

            modelBuilder.Entity<Prediction>()
            .HasIndex(p => new
            {
                p.UserId,
                p.MatchId,
                p.Innings,
                p.OverNumber

            })
            .IsUnique();
        }
    }
}