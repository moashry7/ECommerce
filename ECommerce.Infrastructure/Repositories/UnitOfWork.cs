using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Interceptors;
using System.Collections.Concurrent;

namespace ECommerce.Infrastructure.Repositories
{
    public class UnitOfWork(
        StoreDbContext dbContext,
        ISoftDeleteInterceptor softDeleteInterceptor,
        IAuditInterceptor auditInterceptor) : IUnitOfWork
    {
        private readonly ConcurrentDictionary<Type, object> _repos = new();

        public IRepository<T> Repository<T>() where T : BaseEntity
            => (IRepository<T>)_repos.GetOrAdd(typeof(T), _ => new Repository<T>(dbContext));

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            softDeleteInterceptor.Apply(dbContext);
            auditInterceptor.Apply(dbContext);
            return await dbContext.SaveChangesAsync(ct);
        }
    }
}