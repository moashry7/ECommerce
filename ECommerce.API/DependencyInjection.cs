using Asp.Versioning;
using ECommerce.API.Exceptions;
using ECommerce.API.Extensions;
using ECommerce.API.Filters;
using ECommerce.API.Middlewares;
using System.Reflection;

namespace ECommerce.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {

            services.AddProblemDetails();

            services.AddExceptionHandler<GlobalExceptionMiddleware>();
           
            services.AddControllers(option=>
            {
                option.Filters.Add<AuditActionFilter>();
            
            });
            
            services.AddApiRateLimiting();
            services.AddEndpointsApiExplorer();//If You Use Minimal API


            services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
            });


            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
              .AddMvc()
              .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";      // v1, v2
                options.SubstituteApiVersionInUrl = true; // يستبدل {version} في الـ URL
            });

            services.AddExceptionHandler<ValidationExceptionHandler>();
            services.AddProblemDetails();
            return services;
        }
    }
}
