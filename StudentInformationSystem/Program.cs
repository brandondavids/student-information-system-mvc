/*
 * Name: Brandon David Sinambela
 * NIM: 2481001
 * Course: .NET Framework Programming
*/

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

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

// start application
app.Run();
