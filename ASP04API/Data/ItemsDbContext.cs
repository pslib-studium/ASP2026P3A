using ASP04API.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP04API.Data
{
    public class ItemsDbContext: DbContext
    {
        public ItemsDbContext(DbContextOptions<ItemsDbContext> options) : base(options)
        {
        }
        public DbSet<Item> Items { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 1, Value = 1 },
                new Item { Id = 2, Value = 2 },
                new Item { Id = 3, Value = 3 }
            );
        }
    }
}
