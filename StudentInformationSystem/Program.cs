/*
 * Name: Brandon David Sinambela
 * NIM: 2481001
 * Course: .NET Framework Programming
*/
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DbContext
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing database connection.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// serve static files such as CSS and JavaScript
app.UseRouting();

// enable authorization middleware
app.UseAuthorization();

app.MapStaticAssets();

// configure the default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// enable attribute-routed API controllers
app.MapControllers();

// Development-only seeding block
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await StudentSeeder.SeedAsync(db);
}

// start application
app.Run();
