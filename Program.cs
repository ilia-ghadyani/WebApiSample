using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiSample.ApplicationServices.Contracts;
using WebApiSample.ApplicationServices.Services;
using WebApiSample.Models;
using WebApiSample.Models.Services.Contracts;
using WebApiSample.Models.Services.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure the connection string
var connectionstring = builder.Configuration
    .GetConnectionString("ProjectDbContext")
    ?? throw new InvalidOperationException
    ("Connection string 'ProjectDbContext' not found.");

// Register ProjectDbContext in the dependency injection container
builder.Services.AddDbContext<ProjectDbContext>(options => options.UseSqlServer(connectionstring));

// Register PersonRepository for dependency injection
builder.Services.AddScoped<IPersonRepository , PersonRepository>();
// Register PersonApplicationService for dependency injection
builder.Services.AddScoped<IPersonApplicationService , PersonApplicationService>();

// Register ProductRepository for dependency injection
builder.Services.AddScoped<IProductRepository, ProductRepository>();
// Register ProductApplicationService for dependency injection
builder.Services.AddScoped<IProductApplicationService, ProductApplicationService>();


// Disable automatic ModelState validation so that validation errors can be handled manually inside Controller actions.
builder.Services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
