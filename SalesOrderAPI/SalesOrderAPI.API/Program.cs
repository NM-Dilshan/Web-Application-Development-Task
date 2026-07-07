using Microsoft.EntityFrameworkCore;
using AutoMapper;
using SalesOrderAPI.Application.Interfaces;
using SalesOrderAPI.Application.Mapping;
using SalesOrderAPI.Application.Services;
using SalesOrderAPI.Common.Exceptions;
using SalesOrderAPI.Infrastructure.Data;
using SalesOrderAPI.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IMapper>(provider =>
{
    var configuration = new MapperConfiguration(config => config.AddProfile<SalesOrderProfile>());
    return configuration.CreateMapper();
});
builder.Services.AddDbContext<SalesOrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddLogging();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseCors("AllowFrontend");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");

    try
    {
        var context = scope.ServiceProvider.GetRequiredService<SalesOrderDbContext>();
        await DbInitializer.SeedAsync(context);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Database initialization skipped because SQL Server or LocalDB is not available.");
    }
}

app.Run();
