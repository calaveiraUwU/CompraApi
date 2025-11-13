using Microsoft.EntityFrameworkCore;
using CompraApi.Models;

namespace CompraApi.Data
{
    public class InventarioContext : DbContext
    {
        public InventarioContext(DbContextOptions<InventarioContext> options)
            : base(options)
        {
        }

        public DbSet<Item> Items { get; set; }
    }
}
    