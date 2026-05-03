using InvoiceProject.Api.OpenApiTransformers;
using InvoiceProject.Application.Settings;
using InvoiceProject.Domain.Entites;
using InvoiceProject.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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

		services
		.AddIdentity<ApplicationUser, ApplicationRole>()
		.AddEntityFrameworkStores<ApplicationDbContext>()
		.AddDefaultTokenProviders();

		services.AddOptions<JwtOptions>()
			.Bind(configuration.GetSection(JwtOptions.sectionName))
			.ValidateDataAnnotations()
			 .ValidateOnStart();

		var JwtSettings = configuration.GetSection(JwtOptions.sectionName).Get<JwtOptions>();

		services.AddAuthentication(options =>
		{
			options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

		})
			.AddJwtBearer(o =>
			{
				o.SaveToken = true;
				o.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuerSigningKey = true,
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidIssuer = JwtSettings?.Issuer,
					ValidAudience = JwtSettings?.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSettings?.Key!))
				};
			});

		services.Configure<IdentityOptions>(options =>
		{
			options.Password.RequiredLength = 8;
			options.User.RequireUniqueEmail = true;
			options.SignIn.RequireConfirmedEmail = true;
		});

		services.AddOpenApi(options =>
		{
			options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
		});


		return services;
	}
}