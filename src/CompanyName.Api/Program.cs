using CompanyName.Api.Endpoints;
using CompanyName.Application;
using CompanyName.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("Default")
    ?? "Server=localhost;Database=CompanyName;Trusted_Connection=True;TrustServerCertificate=True");

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapOrderEndpoints();

app.Run();

/// <summary>Entry point marker, used by the integration test host.</summary>
public partial class Program;
