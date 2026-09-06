using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // 1. Supply test configuration
        // These values are used instead of the normal development settings.
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "ThisIsASecretKeyForTestingPurposesOnly123456!",

                    ["Jwt:Secret"] =
                        "ThisIsASecretKeyForTestingPurposesOnly123456!",

                    ["Jwt:Issuer"] =
                        "TmsTestIssuer",

                    ["Jwt:Audience"] =
                        "TmsTestAudience"
                });
        });

        // 2. Replace the production database with
        // an isolated In-Memory database for testing.
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registrations.
            services.RemoveAll<DbContextOptions<TmsDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<TmsDbContext>();

            // Create an internal service provider
            // for the EF Core In-Memory provider.
            var inMemoryProvider = new ServiceCollection()
                .AddEntityFrameworkInMemoryDatabase()
                .BuildServiceProvider();

            // Register the test database.
            services.AddDbContext<TmsDbContext>(options =>
            {
                options.UseInMemoryDatabase("TmsTestDb");
                options.UseInternalServiceProvider(inMemoryProvider);
            });
        });
    }
}