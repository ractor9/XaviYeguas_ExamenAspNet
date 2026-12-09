using Microsoft.EntityFrameworkCore;
using Examen;

namespace Examen
{
    public class StreamingContext : DbContext
    {
        public StreamingContext(DbContextOptions<StreamingContext> options) : base(options) { }

        public DbSet<Canal> Canals { get; set; }
        public DbSet<Emissio> Emissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Emissio>()
                .HasOne(e => e.Canal)
                .WithMany(c => c.Emissions)
                .HasForeignKey("CanalID")
                .IsRequired();
            modelBuilder.Entity<Emissio>()
                .Property(e => e.Categoria)
                .HasConversion<string>();
        }
    }
}
