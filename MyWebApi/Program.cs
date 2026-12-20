using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repositories;
using Services;

var builder = WebApplication.CreateBuilder(args);
//string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=storeDB;Integrated Security=True;Trust Server Certificate=True";

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<Repositories.Irepository, Repositories.repository>();
builder.Services.AddDbContext<DbContext>();
builder.Services.AddDbContext<storeDBContext>(option=>option.UseSqlServer(builder.Configuration.GetConnectionString("home")),ServiceLifetime.Transient);
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IServiecePassword, ServiecePassword>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddOpenApi();
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddAutoMapper(typeof(Services.Mapper).Assembly);
builder.Host.UseNLog();

var app = builder.Build();

// Configure the HTTP request pipeline.


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
