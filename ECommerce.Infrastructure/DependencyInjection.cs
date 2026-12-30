using ECommerce.Domain.Repositories;
using ECommerce.Infrastructure.Caching;
using ECommerce.Infrastructure.Identity;
using ECommerce.Infrastructure.Payments;
using ECommerce.Infrastructure.Services;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Interceptors;
using ECommerce.Infrastructure.Persistence.Queries;
using ECommerce.Infrastructure.Persistence.Seeding;
using ECommerce.Infrastructure.Repositories;
using ECommerce.UseCases.Brands;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Common.Settings;
using ECommerce.UseCases.Products;
using ECommerce.UseCases.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            var isDevelopment = config["ASPNETCORE_ENVIRONMENT"] == "Development";

            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"), sql =>
                    sql.MigrationsHistoryTable("__ApplicationMigrationsHistory", "app"));

                if (isDevelopment)
                    options.EnableSensitiveDataLogging();
            });

            services.AddDbContext<IdentityStoreDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"), sql =>
                    sql.MigrationsHistoryTable("__IdentityMigrationsHistory", "app"));

                if (isDevelopment)
                    options.EnableSensitiveDataLogging();
            });
            services.Configure<JwtSettings>(config.GetSection(JwtSettings.SectionName));


            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IReadRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDataSeeder, ProductBrandSeeder>();
            services.AddScoped<IDataSeeder, ProductTypeSeeder>();
            services.AddScoped<IDataSeeder, DeliveryMethodSeeder>();
            services.AddScoped<IDataSeeder, IdentitySeeder>();
            services.AddScoped<IDataSeeder, ProductSeeder>();
            services.AddScoped<ISoftDeleteInterceptor, SoftDeleteInterceptor>();
            services.AddScoped<DataBaseSeeder>();
            services.AddScoped<IProductQueryService, ProductQueryService>();
            services.AddScoped<IBrandQueryService, BrandQueryService>();
            services.AddScoped<ITypeQueryService, TypeQueryService>();

            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.Configure<EmailVerificationSettings>(config.GetSection("EmailVerification"));
            services.AddScoped<IEmailVerificationCodeStore, HybridEmailVerificationCodeStore>();
            services.Configure<EmailSettings>(config.GetSection(EmailSettings.SectionName));
            // No SMTP host configured (local development): print the email to the console instead.
            if (string.IsNullOrWhiteSpace(config["Email:Host"]))
                services.AddScoped<IEmailSender, NoOpEmailSender>();
            else
                services.AddScoped<IEmailSender, FluentEmailSender>();
            services.AddScoped<IAuditInterceptor, AuditInterceptor>();
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.Configure<StripeSettings>(config.GetSection(StripeSettings.SectionName));
            services.AddScoped<IPaymentService, StripePaymentService>();
            services.Configure<CloudinarySettings>(config.GetSection(nameof(CloudinarySettings)));
            services.AddScoped<IAttachmentService, AttachmentService>();

            AddBasketCaching(services, config);
            
                return services;
        }

        private static void AddBasketCaching(IServiceCollection services, IConfiguration config)
        {
            services
                .AddOptions<CacheEntryPolicy>("BasketEntity")
                .Bind(config.GetSection("CachedAggregates:Basket"))
                .ValidateOnStart();

            services.AddSingleton<IValidateOptions<CacheEntryPolicy>, CacheEntryPolicyValidator>();

            var redisConnection = config.GetConnectionString("Redis");

            if (!string.IsNullOrWhiteSpace(redisConnection))
            {
                services.AddStackExchangeRedisCache(options =>
                    options.Configuration = redisConnection);
            }
            

            services.AddHybridCache();

            services.AddScoped(typeof(ICachedAggregateStore<>), typeof(HybridCacheAggregateStore<>));
            services.AddScoped<IBasketStore, HybridBasketStore>();
        }

    }
}