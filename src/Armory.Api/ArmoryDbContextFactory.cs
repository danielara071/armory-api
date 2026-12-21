using Armory.Application.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Armory.Infrastructure.Persistence;

public sealed class ArmoryDbContextFactory : IDesignTimeDbContextFactory<ArmoryDbContext>
{
    public ArmoryDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(ErrorMessages.MissingDefaultConnection);
        var options = new DbContextOptionsBuilder<ArmoryDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new ArmoryDbContext(options);
    }
}
