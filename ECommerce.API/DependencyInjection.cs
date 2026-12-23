using Asp.Versioning;
using ECommerce.API.Exceptions;
using ECommerce.API.Extensions;
using ECommerce.API.Filters;
using ECommerce.API.Middlewares;
using ECommerce.Infrastructure.Identity;
using ECommerce.UseCases.Common.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;

namespace ECommerce.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services,IConfiguration config)
        {

            services.AddProblemDetails();

           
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
                options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("bearer", document)] = []
                });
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
            services.AddExceptionHandler<GlobalExceptionMiddleware>();
            services.AddProblemDetails();
            
            services.AddIdentity<ApplicationUser, ApplicationRole>(options => 
            {
                options.Password.RequiredLength = 8;

                options.User.RequireUniqueEmail = true;
            })
                    .AddEntityFrameworkStores<IdentityStoreDbContext>()
                    .AddDefaultTokenProviders();

            var jwtSettings = config.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
          ?? throw new InvalidOperationException($"Configuration section '{JwtSettings.SectionName}' is missing.");


            services
          .AddAuthentication(options =>
          {
              options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
              options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
          })
          .AddJwtBearer(options =>
          {
              options.TokenValidationParameters = new TokenValidationParameters
              {
                  ValidateIssuer = true,
                  ValidIssuer = jwtSettings.Issuer,
                  ValidateAudience = true,
                  ValidAudience = jwtSettings.Audience,
                  ValidateIssuerSigningKey = true,
                  IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                  ValidateLifetime = true,
                  ClockSkew = TimeSpan.Zero
              };
          });



            services.AddAuthorization();


            return services;
        }
    }
}
