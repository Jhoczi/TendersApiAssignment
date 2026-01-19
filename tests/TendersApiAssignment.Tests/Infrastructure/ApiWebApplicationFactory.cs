using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TendersApiAssignment.Infrastructure.Persistence;

namespace TendersApiAssignment.Tests.Infrastructure;

public sealed class ApiWebApplicationFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((context, configBuilder) =>
        {
            var overrides = new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = connectionString
            };

            configBuilder.AddInMemoryCollection(overrides);
        });
        
        builder.ConfigureServices(services =>
        {
            var dbContextOptions = services.SingleOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<TendersDbContext>));

            if (dbContextOptions is not null)
                services.Remove(dbContextOptions);
            
            services.AddDbContext<TendersDbContext>(o =>
                o.UseNpgsql(connectionString));
        });
    }
}