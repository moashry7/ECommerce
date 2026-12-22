using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Interceptors
{
    public interface ISoftDeletInterceptor
    {
        public void Apply(DbContext context);
    }
}