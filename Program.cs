using GymManagement.Contexts;
using GymManagement.Data;
using Microsoft.EntityFrameworkCore;

// createbuilder
var builder = WebApplication.CreateBuilder(args);

// register services - tell asp.net core which features the app needs
// register controllers and razor views - enables mvc
builder.Services.AddControllersWithViews();
// register dbcontext - ef core uses sql server and the connection string in appsettings.json
builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// build => creates the app using the registered services
var app = builder.Build();

// ! means not - show the error page outside development
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// middleware - serves css, js and images from wwwroot
app.UseStaticFiles();
// routing => matches the url to an endpoint
app.UseRouting();
// authorization middleware - checks endpoint access rules if configured
app.UseAuthorization();

// default route - home/index when no controller or action is supplied; id? is optional
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// seed the database after setup - run the migration commands before starting the app
// scope - resolve a scoped dbcontext and dispose it after seeding
using (var scope = app.Services.CreateScope())
{
    // getrequiredservice => retrieves the registered dbcontext from dependency injection
    var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    DatabaseSeeder.SeedPlans(context, app.Environment.ContentRootPath);
}

// start the app - it now listens for requests
app.Run();
