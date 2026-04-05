using InvoiceProject.Application.Interfaces.IRepository;
using InvoiceProject.Infrastructure.Data;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceProject.Infrastructure.Implementation.Repository;
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
	private readonly ApplicationDbContext _context;
	public GenericRepository(ApplicationDbContext context)
	{
		_context = context;

	}


	public IQueryable<T> GetAsQueryable()
	{
		return _context.Set<T>().AsQueryable();
	}

	public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
	{
		await _context.Set<T>().AddAsync(entity);
	}

	public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
	{
		await _context.Set<T>().AddRangeAsync(entities, cancellationToken);
	}

	public void Delete(T entity, CancellationToken cancellationToken = default)
	{
		_context.Set<T>().Remove(entity);
	}

	public void DeleteRange(IEnumerable<T> entities, CancellationToken cancellationToken = default)
	{
		_context.Set<T>().RemoveRange(entities);
	}

	public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
	{

		IQueryable<T> query = _context.Set<T>();
		foreach (var include in includes)
		{
			query = query.Include(include);
		}
		return await query.Where(criteria).AsNoTracking().ToListAsync(cancellationToken);
	}

	public async Task<T> FindAsync(Expression<Func<T, bool>> criteria, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
	{
		IQueryable<T> query = _context.Set<T>();
		foreach (var include in includes)
		{
			query = query.Include(include);
		}
		return await query.SingleOrDefaultAsync(criteria, cancellationToken);
	}

	public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		return await _context.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
	}


	public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		return await _context.Set<T>().FindAsync(id, cancellationToken);
	}

	public void Update(T entity)
	{
		_context.Set<T>().Update(entity);
	}
}
