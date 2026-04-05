using InvoiceProject.Application.Interfaces.IRepository;
using InvoiceProject.Domain.Entites;
using InvoiceProject.Infrastructure.Data;

namespace InvoiceProject.Infrastructure.Implementation.Repository;
public class InvoiceItemsRepository : GenericRepository<InvoiceItem>, IInvoiceItemsRepository
{
	public InvoiceItemsRepository(ApplicationDbContext context) : base(context)
	{
	}
}
