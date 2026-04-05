using InvoiceProject.Api;
using InvoiceProject.Application;
using InvoiceProject.Infrastructure;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddApplicationDependencies();
builder.Services.AddInfrastructureDependencies(builder.Configuration);
builder.Services.AddApiDependencies(builder.Configuration);

builder.Host.UseSerilog((context, configuration)
   => configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
	app.MapScalarApiReference();
}
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

app.UseCors();
app.UseAuthorization();

app.MapControllers();
app.UseExceptionHandler();

app.Run();
