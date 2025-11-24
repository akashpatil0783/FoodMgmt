using FoodMgmt.Applictiones.Interface;
using FoodMgmt.Applictiones.Servires;
using FoodMgmt.Infrastruchares.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDBContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefultConnection")));
builder.Services.AddScoped<IBrandServires, BrandServires>();
builder.Services.AddScoped<IProductsServires, ProducetServires>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();
//red me 
app.MapControllers();

app.Run();
