using InvoiceProject.Domain.Entites;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace InvoiceProject.Infrastructure.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{

	public DbSet<Invoice> Invoices { get; set; } = default!;
	public DbSet<Customer> Customers { get; set; } = default!;
	public DbSet<Product> Products { get; set; } = default!;
	public DbSet<InvoiceItem> InvoiceItems { get; set; } = default!;
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(assembly: Assembly.GetExecutingAssembly());
		base.OnModelCreating(modelBuilder);

	}
}