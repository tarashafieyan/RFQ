using Microsoft.EntityFrameworkCore;
using RFQ.Entities;
namespace RFQ.Entities
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<RFQ> RFQs { get; set; }
        public DbSet<Supplier> suppliers { get; set; }

    }
}
