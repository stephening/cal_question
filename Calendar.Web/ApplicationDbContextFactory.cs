using Calendar.Shared.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Calendar.Web;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
	public ApplicationDbContext CreateDbContext(string[] args)
	{
		// Build configuration to read connection string from appsettings.json
		IConfigurationRoot configuration = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory()) // Path to your project with appsettings.json
			.AddJsonFile("appsettings.json") // Load base config
			.AddJsonFile($"appsettings.Development.json", optional: true) // Load environment-specific config
			.Build();

		// Configure DbContext options
		var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
		optionsBuilder.UseSqlServer(
			configuration.GetConnectionString("DefaultConnection"),
			b => b.MigrationsAssembly("Calendar.Web") // Optional: Specify migration project if different
		);

		return new ApplicationDbContext(optionsBuilder.Options);
	}
}