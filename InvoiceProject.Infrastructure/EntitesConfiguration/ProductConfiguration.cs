using InvoiceProject.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceProject.Infrastructure.EntitesConfiguration;
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
	public void Configure(EntityTypeBuilder<Product> builder)
	{
		builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
		builder.Property(p => p.Code).IsRequired().HasMaxLength(150);
		builder.Property(p => p.UnitPrice).IsRequired().HasPrecision(18, 2);
		builder.Property(p => p.StockQuantity).IsRequired();

		builder.HasIndex(p => p.Code).IsUnique();
	}
}
