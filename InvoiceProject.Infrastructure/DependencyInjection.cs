using InvoiceProject.Application.Interfaces.IServices;
using InvoiceProject.Application.Interfaces.IUnitOfWork;
using InvoiceProject.Infrastructure.Implementation.Services;
using InvoiceProject.Infrastructure.Implementation.UnitOfWork;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceProject.Infrastructure;
public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddScoped<IUnitOfWork, UnitOfWork>();
		services.AddScoped<IProductServices, ProductServices>();
		services.AddScoped<ICustomerService, CustomerService>();
		services.AddScoped<IInvoiceService, InvoiceService>();
		services.AddScoped<IAnalysisService, AnalysisService>();
		return services;
	}
}
