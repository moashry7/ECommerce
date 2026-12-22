using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Interceptors
{
    public sealed class SoftDeletInterceptor : ISoftDeletInterceptor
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
