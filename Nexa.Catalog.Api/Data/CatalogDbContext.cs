using Microsoft.EntityFrameworkCore;
using Nexa.Catalog.Api.Entities;

namespace Nexa.Catalog.Api.Data
{
    public class CatalogDbContext : DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
        {
        }

        public DbSet<Show> Shows => Set<Show>();

        public DbSet<TicketType> TicketTypes => Set<TicketType>();

        public DbSet<Venue> Venues => Set<Venue>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Show>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired();
            });

            modelBuilder.Entity<TicketType>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired();
                entity.Property(e => e.Preco).HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<Venue>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
