using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FridgeGen.Infrastructure.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "FridgeGen.API"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            // .AddEnvironmentVariables()  ← УДАЛИТЕ ЭТУ СТРОКУ
            .Build();
        
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(config["ConnectionStrings:DefaultConnection"] ?? config["DATABASE_URL"] ?? "Host=localhost;Database=fridgegen;Username=postgres;Password=postgres");
        
        return new AppDbContext(options.Options);
    }
}
