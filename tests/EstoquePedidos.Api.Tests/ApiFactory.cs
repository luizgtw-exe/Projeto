using EstoquePedidos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EstoquePedidos.Api.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly Dictionary<string, string?> _originalJwtSettings = new()
    {
        ["Jwt__Secret"] = Environment.GetEnvironmentVariable("Jwt__Secret"),
        ["Jwt__Issuer"] = Environment.GetEnvironmentVariable("Jwt__Issuer"),
        ["Jwt__Audience"] = Environment.GetEnvironmentVariable("Jwt__Audience")
    };

    public ApiFactory()
    {
        // Minimal hosting reads environment configuration before the test web host is configured.
        Environment.SetEnvironmentVariable("Jwt__Secret", "test-only-secret-that-is-long-enough-for-hmac-sha256");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "EstoquePedidos.Test");
        Environment.SetEnvironmentVariable("Jwt__Audience", "EstoquePedidos.Test.Client");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "test-only-secret-that-is-long-enough-for-hmac-sha256",
                ["Jwt:Issuer"] = "EstoquePedidos.Test",
                ["Jwt:Audience"] = "EstoquePedidos.Test.Client"
            }));

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<AppDbContext>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
            foreach (var (key, value) in _originalJwtSettings)
                Environment.SetEnvironmentVariable(key, value);
        }
    }
}
