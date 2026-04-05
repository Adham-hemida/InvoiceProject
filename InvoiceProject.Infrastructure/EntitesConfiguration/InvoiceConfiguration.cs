using InvoiceProject.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceProject.Infrastructure.EntitesConfiguration;
public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
	public void Configure(EntityTypeBuilder<Invoice> builder)
	{
		builder.Property(i => i.InvoiceNumber).IsRequired().HasMaxLength(20);
		builder.Property(i => i.SubTotal).IsRequired().HasPrecision(18, 2);
		builder.Property(i => i.TaxAmount).IsRequired().HasPrecision(18, 2);
		builder.Property(i => i.DiscountAmount).IsRequired().HasPrecision(18, 2);
		builder.Property(i => i.TotalAmount).IsRequired().HasPrecision(18, 2);
		builder.Property(i => i.Status).IsRequired().HasMaxLength(20);
	}
}
