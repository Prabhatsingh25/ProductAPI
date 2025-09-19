using Microsoft.EntityFrameworkCore;
using ProductsApi.Models;

namespace ProductsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasSequence<int>("ProductSequence", schema: "shared")
                .StartsAt(100000)
                .IncrementsBy(1);

            modelBuilder.Entity<Product>()
                .Property(p => p.ProductNumber)
                .HasDefaultValueSql("NEXT VALUE FOR shared.ProductSequence");
        }
    }
}
