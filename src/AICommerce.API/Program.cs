using AICommerce.API.Exceptions;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Application.Interfaces.Services;
using AICommerce.Application.Services;
using AICommerce.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// Controllers
// ==========================================

builder.Services.AddControllers();

// ==========================================
// Global Exception Handling
// ==========================================

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// ==========================================
// Application Services
// ==========================================

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();

// ==========================================
// Infrastructure - InMemory Repositories
// ==========================================

builder.Services.AddSingleton<
    IProductRepository,
    InMemoryProductRepository>();

builder.Services.AddSingleton<
    ICustomerRepository,
    InMemoryCustomerRepository>();

builder.Services.AddSingleton<
    ISupplierRepository,
    InMemorySupplierRepository>();

// ==========================================
// Build Application
// ==========================================

var app = builder.Build();

// ==========================================
// HTTP Pipeline
// ==========================================

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

// ==========================================
// Integration Tests Support
// ==========================================

public partial class Program { }