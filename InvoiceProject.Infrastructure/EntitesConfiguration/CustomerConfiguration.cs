using InvoiceProject.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceProject.Infrastructure.EntitesConfiguration;
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
	public void Configure(EntityTypeBuilder<Customer> builder)
	{
		builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
		builder.Property(c => c.Type).IsRequired().HasMaxLength(25);
		builder.Property(c => c.Phone).HasMaxLength(25);
		builder.Property(c => c.City).HasMaxLength(25);
		builder.Property(c => c.Governate).HasMaxLength(25);
		builder.Property(c => c.Street).HasMaxLength(25);
		builder.Property(c => c.TaxNumber).HasMaxLength(50);
		builder.Property(c => c.NationalId).HasMaxLength(50);

	}	
}
