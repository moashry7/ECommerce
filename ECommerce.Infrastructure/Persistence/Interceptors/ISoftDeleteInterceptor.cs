using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Interceptors
{
    public interface ISoftDeleteInterceptor
    {
        public void Apply(DbContext context);
    }
}