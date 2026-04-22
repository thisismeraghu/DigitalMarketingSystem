using DigitalMarketing.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DigitalMarketing.WebApi.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    // DB name is fixed per factory instance so all requests within a factory share the same DB
    private readonly string _dbName = "TestDb_" + Guid.NewGuid().ToString("N");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Suppress noisy logging in tests
        builder.ConfigureLogging(logging =>
        {
            logging.ClearProviders();
            logging.SetMinimumLevel(LogLevel.Warning);
        });

        builder.ConfigureServices(services =>
        {
            // Remove ALL EF Core descriptors for AppDbContext to avoid
            // "multiple database providers registered" conflict
            var toRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    (d.ServiceType.IsGenericType &&
                     d.ServiceType.GetGenericTypeDefinition() == typeof(IDbContextOptionsConfiguration<>)) ||
                    d.ServiceType == typeof(AppDbContext))
                .ToList();

            foreach (var descriptor in toRemove)
                services.Remove(descriptor);

            // Re-register with InMemory provider — _dbName is fixed per factory instance
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });

        builder.UseEnvironment("Test");
    }
}
