using Microsoft.EntityFrameworkCore;
using RFQ.Entities;
namespace RFQ.Entities
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<RFQEntity> RFQs { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

    }
}
