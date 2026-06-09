using Microsoft.EntityFrameworkCore;

namespace ProductManagement_usingCRUD_Operations.Models
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
