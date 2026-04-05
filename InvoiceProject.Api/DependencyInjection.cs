using InvoiceProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Api;

public static class DependencyInjection
{
	public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration configuration)
	{
		var allowOrigins = configuration.GetSection("AllowOrigins").Get<string[]>();

		services.AddCors(options =>
		options.AddDefaultPolicy(bulider =>
		{
			bulider.AllowAnyMethod()
			.AllowAnyHeader()
			.WithOrigins(allowOrigins!);
		}));

		var connectionString = configuration.GetConnectionString("DefaultConnection")
			?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

		services.AddDbContext<ApplicationDbContext>(options =>
			options.UseSqlServer(connectionString));

		return services;
	}
}