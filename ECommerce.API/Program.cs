using ECommerce.API;
using ECommerce.Infrastructure;
using ECommerce.Infrastructure.Identity;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeding;
using ECommerce.UseCases;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddOutputCache(option =>
    {
        option.AddPolicy("Products", policy =>
        {
            policy.Expire(TimeSpan.FromMinutes(1))
                  .Tag("products");
        });
    });
    builder.Services.AddPresentation(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddApplication();

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    app.UseExceptionHandler();

    app.UseOutputCache();


    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            foreach (var description in app.DescribeApiVersions())
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant());
            }
        });

        await using var scope = app.Services.CreateAsyncScope();

        var dbSeed = scope.ServiceProvider.GetRequiredService<DataBaseSeeder>();
        var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

        var identityDb = scope.ServiceProvider.GetRequiredService<IdentityStoreDbContext>();
        await identityDb.Database.MigrateAsync();
        await dbContext.Database.MigrateAsync();
        await dbSeed.SeedAll();
    }

    // app.UseHttpsRedirection();   // لو محتاجه
    
    app.UseAuthentication();
    app.UseRateLimiter();
    app.UseAuthorization();
  
    app.MapControllers();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}