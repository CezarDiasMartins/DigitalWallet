using Microsoft.EntityFrameworkCore;
using Transactions.Application.Interfaces;
using Transactions.Infrastructure.Context;
using System.Linq.Expressions;

namespace Transactions.Infrastructure.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    private readonly TransactionsDbContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public Repository(TransactionsDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FindAsync([id], cancellationToken);
    }

    public async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking() // O EF retorna as entidades sem acompanhá-las, reduzindo custos
            .ToListAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
    {
        return _dbSet.AnyAsync(predicate, cancellationToken);
    }

    public void Add(TEntity entity)
    {
        _dbSet.Add(entity);
    }

    public void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(TEntity entity)
    {
        _dbSet.Remove(entity);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<(List<TEntity> Data, int TotalData)> GetPagedAsync(int page, int quantityData, CancellationToken cancellationToken = default)
    {
        if (page < 0)
            throw new ArgumentOutOfRangeException(nameof(page), "A página deve ser maior ou igual a zero.");

        if (quantityData <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantityData), "A quantidade por página deve ser maior que zero.");

        var skip = checked(page * quantityData);
        var query = _dbSet.AsNoTracking(); // O EF retorna as entidades sem acompanhá-las, reduzindo custos
        var totalData = await query.CountAsync(cancellationToken);

        var data = await query
            .OrderBy(entity => EF.Property<int>(entity, "Id"))
            .Skip(skip)
            .Take(quantityData)
            .ToListAsync(cancellationToken);

        return (data, totalData);
    }
}