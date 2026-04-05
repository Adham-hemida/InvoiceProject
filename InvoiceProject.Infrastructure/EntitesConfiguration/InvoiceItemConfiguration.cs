using InvoiceProject.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceProject.Infrastructure.EntitesConfiguration;
public class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
	public void Configure(EntityTypeBuilder<InvoiceItem> builder)
	{
		builder.Property(i => i.Quantity).IsRequired();
		builder.Property(i => i.UnitPrice).IsRequired().HasPrecision(18,2);
		builder.Property(i => i.Discount).IsRequired().HasPrecision(18,2).HasDefaultValue(0);
		builder.Property(i => i.TaxPercentage).IsRequired().HasPrecision(18,2).HasDefaultValue(14);


	}
}
