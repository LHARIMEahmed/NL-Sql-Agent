using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NaturalLanguageSqlAgent.Domain.Models;

namespace NaturalLanguageSqlAgent.Infrastructure.Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(255);
            
            builder.HasIndex(c => c.Email);
            builder.HasIndex(c => c.FirstName);
            builder.HasIndex(c => c.LastName);
            builder.HasIndex(c => c.PhoneNumber);
            builder.HasIndex(c => c.CreatedAt);
        }
    }
}
