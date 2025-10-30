using Microsoft.EntityFrameworkCore;
using Concessionaria.Infrastructure.Data;
using Concessionaria.Infrastructure.Repositories;
using Concessionaria.Application.Interfaces;
using Concessionaria.Application.Services;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ConcessionariaDbContext>(options =>
options.UseSqlServer(connectionString));


builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleService, VehicleService>();

builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();


app.MapControllerRoute(
name: "default",
pattern: "{controller=Vehicles}/{action=Index}/{id?}");


app.Run();