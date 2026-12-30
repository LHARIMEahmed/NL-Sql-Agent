using Microsoft.EntityFrameworkCore;
using NaturalLanguageSqlAgent.Domain.Models;
using NaturalLanguageSqlAgent.Infrastructure.Persistence.Configurations;

namespace NaturalLanguageSqlAgent.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<Order> Orders =>  Set<Order>();
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerConfiguration).Assembly);
        }
    }
}
