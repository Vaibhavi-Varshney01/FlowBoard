using Microsoft.EntityFrameworkCore;

namespace FlowBoard.List.Infrastructure
{
    public class ListDbContext : DbContext
    {
        public ListDbContext(DbContextOptions<ListDbContext> options)
            : base(options) { }

        public DbSet<Models.TaskList> TaskLists => Set<Models.TaskList>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure positions are unique per board among active (non-archived) lists
            // enforced at the application layer; partial unique index via migration
            modelBuilder.Entity<Models.TaskList>()
                .HasIndex(l => new { l.BoardId, l.Position })
                .HasFilter("is_archived = false")
                .IsUnique();
        }
    }
}