using Microsoft.EntityFrameworkCore;
using Mission07_Alder.Data;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services (controllers + views).
builder.Services.AddControllersWithViews();

// Register EF Core DbContext using SQLite.
// Connection string is stored in appsettings.json under ConnectionStrings:MovieConnection.
builder.Services.AddDbContext<MovieCollectionContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MovieConnection")));

var app = builder.Build();

// Configure middleware pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Required for serving images/css/js from wwwroot.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default MVC route.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();