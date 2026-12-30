using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NaturalLanguageSqlAgent.Domain.Models;

namespace NaturalLanguageSqlAgent.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.ProductName)
                .IsRequired()
                .HasMaxLength(200);


            builder.HasIndex(o => o.ProductName);
            builder.HasIndex(o => o.Amount);
            builder.HasIndex(o => o.CreatedAt);

            builder.Property(o => o.Amount)
                .HasPrecision(18, 2);

            builder.HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);
        }
    }
}
