using CarCenter.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CarCenterContext>(options =>
 options.UseSqlite(builder.Configuration.GetConnectionString("CarCenterConnection") ?? "Data Source=carcenter.db"));

var app = builder.Build();

// Initialize DB
using (var scope = app.Services.CreateScope())
{
 var services = scope.ServiceProvider;
 var context = services.GetRequiredService<CarCenterContext>();
 DbInitializer.Initialize(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
 app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
