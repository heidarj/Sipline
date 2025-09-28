using Microsoft.EntityFrameworkCore;
using Sipline.Domain.Events;
using Sipline.Domain.Beers;

namespace Sipline.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Beer> Beers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // TODO: Configure entity mappings for Cosmos provider
        }
    }
}
