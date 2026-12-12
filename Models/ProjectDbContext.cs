using Microsoft.EntityFrameworkCore;
using WebApiSample.Models.DomainModels.PersonAggregates;
using WebApiSample.Models.DomainModels.ProductAggregates;

namespace WebApiSample.Models
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            
        }

        public DbSet<Person> Person { get; set; }
        public DbSet<Product> Product { get; set; }
    }
}