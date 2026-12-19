using Tsvetkov.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Tsvetkov.API.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Dancer> Dancers => Set<Dancer>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasIndex(c => c.NormalizedName).IsUnique();
            modelBuilder.Entity<Dancer>()
                .HasOne(b => b.Category).WithMany()
                .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
