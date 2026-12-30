using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace ECommerce.Infrastructure.Persistence.Interceptors
{
    public sealed class SoftDeleteInterceptor : ISoftDeleteInterceptor
    {
        public void Apply(DbContext context)
        {
            foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
            {

                if (entry.State != EntityState.Deleted)
                {
                    continue;
                }
                entry.State = EntityState.Modified;
                entry.Entity.MarkAsDeleted();
            }


        }
    }
}
