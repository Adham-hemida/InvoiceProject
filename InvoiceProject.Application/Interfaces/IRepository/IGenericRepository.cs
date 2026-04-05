using System.Linq.Expressions;

namespace InvoiceProject.Application.Interfaces.IRepository;
public interface IGenericRepository<T> where T : class
{
	IQueryable<T> GetAsQueryable();
	Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<T> FindAsync(Expression<Func<T, bool>> criteria, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);
	Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);
	Task AddAsync(T entity, CancellationToken cancellationToken = default);
	void Update(T entity);
	void Delete(T entity, CancellationToken cancellationToken = default);
	void DeleteRange(IEnumerable<T> entities, CancellationToken cancellationToken = default);
	Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
}
