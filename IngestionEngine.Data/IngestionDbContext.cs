using Microsoft.EntityFrameworkCore;
using IngestionEngine.Data.Entities;

namespace IngestionEngine.Data
{
    public class IngestionDbContext : DbContext
    {
        public IngestionDbContext(DbContextOptions<IngestionDbContext> options)
            : base(options)
        {
        }

        public DbSet<FileMetadata> FileMetadata { get; set; }
        public DbSet<StagingSale> StagingSales { get; set; }
        public DbSet<SalesTransaction> SalesTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure entities here
        }
    }
}
