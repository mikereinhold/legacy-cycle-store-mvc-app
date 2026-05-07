// Migrated from Global.asax / Global.asax.cs (ASP.NET MVC 4) to .NET 8 minimal hosting model.
// Original Application_Start() registrations in Global.asax.cs:
//   AreaRegistration.RegisterAllAreas()              -> app.MapAreaControllerRoute() below
//   WebApiConfig.Register(GlobalConfiguration)       -> builder.Services.AddControllers() + app.MapControllers()
//   FilterConfig.RegisterGlobalFilters(GlobalFilters) -> builder.Services.AddControllersWithViews(options => ...)
//   RouteConfig.RegisterRoutes(RouteTable.Routes)     -> app.MapControllerRoute("default", ...)
// Web.config <connectionStrings> and <appSettings> have been migrated to appsettings.json.

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------------------
// Service registrations
// -------------------------------------------------------------------------

// Migrated from FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters):
//   filters.Add(new HandleErrorAttribute());
// HandleErrorAttribute is not available in ASP.NET Core; error handling is
// provided by UseExceptionHandler middleware configured below.
// If a custom HandleErrorAttribute has been ported to IActionFilter, add:
//   options.Filters.Add<HandleErrorAttribute>();
builder.Services.AddControllersWithViews(options =>
{
    // Global filters migrated from FilterConfig.RegisterGlobalFilters.
    // The ASP.NET Core equivalent for HandleErrorAttribute is the exception
    // handler middleware (app.UseExceptionHandler) registered below.
    // Add any additional ported global filters here, e.g.:
    //   options.Filters.Add(new MyCustomActionFilter());
});

// Migrated from WebApiConfig.Register(GlobalConfiguration.Configuration):
//   config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}", ...)
// AddControllers() registers Web API / minimal API controller support.
// The actual "api/{controller}/{id}" route is mapped via app.MapControllers()
// and attribute routing on API controllers further below.
builder.Services.AddControllers();

// -------------------------------------------------------------------------
// ConfigurationManager shim
// Provides static access to IConfiguration for any migrated code that still
// references AdventureWorks.ConfigurationManager.Configuration.
// -------------------------------------------------------------------------
AdventureWorks.ConfigurationManager.Configuration = builder.Configuration;

// -------------------------------------------------------------------------
// Build the application
// -------------------------------------------------------------------------
var app = builder.Build();

// -------------------------------------------------------------------------
// Middleware pipeline
// Ordering follows the recommended ASP.NET Core pipeline sequence:
//   exception handling -> HTTPS redirect -> static files -> routing ->
//   authorization -> endpoints
// -------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    // Detailed developer exception page during local development.
    app.UseDeveloperExceptionPage();
}
else
{
    // Migrated from Web.config <customErrors mode="On">:
    //   <error statusCode="404" redirect="~/Error" />
    //   <error statusCode="500" redirect="~/Error" />
    // Unhandled exceptions redirect to /Error (maps to ErrorController).
    app.UseExceptionHandler("/Error");
    // 4xx status codes (including 404) also redirect to /Error.
    app.UseStatusCodePagesWithRedirects("/Error");
}

// Redirect HTTP -> HTTPS. Configure Kestrel TLS in appsettings.json under
// the "Kestrel" section, or remove this line if TLS is terminated upstream.
app.UseHttpsRedirection();

// Serve static assets from wwwroot/ (replaces IIS static file handling).
app.UseStaticFiles();

// Enable endpoint routing (must precede UseAuthorization and endpoint mapping).
app.UseRouting();

// Authorization middleware (after routing, before endpoint execution).
app.UseAuthorization();

// -------------------------------------------------------------------------
// Endpoint / route registrations
// -------------------------------------------------------------------------

// Migrated from AreaRegistration.RegisterAllAreas():
// Areas are auto-discovered for controllers decorated with [Area("AreaName")].
// The area route is registered first so it takes precedence over the default.
app.MapAreaControllerRoute(
    name: "areas",
    areaName: "{area:exists}",
    pattern: "{area}/{controller=Home}/{action=Index}/{id?}"
);

// Migrated from WebApiConfig.Register:
//   config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}", ...)
// API controllers that use attribute routing ([Route("api/[controller]")])
// are mapped here. The conventional "api/{controller}/{id}" pattern is also
// covered by attribute routes; add an explicit route below if needed.
app.MapControllers();

// Migrated from RouteConfig.RegisterRoutes(RouteTable.Routes):
//   routes.IgnoreRoute("{resource}.axd/{*pathInfo}")  <- .axd handlers not
//       used in ASP.NET Core; no equivalent registration needed.
//   routes.MapRoute(
//       name: "Default",
//       url: "{controller}/{action}/{id}",
//       defaults: new { controller = "Home", action = "Default", id = UrlParameter.Optional }
//   );
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Default}/{id?}"
);

// -------------------------------------------------------------------------
// Run the application
// -------------------------------------------------------------------------
app.Run();

// ---------------------------------------------------------------------------
// ConfigurationManager shim — namespace-scoped to match existing references.
// Migrated from Startup.cs ConfigurationManager helper class.
// ---------------------------------------------------------------------------
namespace AdventureWorks
{
    /// <summary>
    /// Static shim providing global access to <see cref="IConfiguration"/>.
    /// Replaces the legacy System.Configuration.ConfigurationManager usage
    /// introduced during the initial CTA migration pass (Startup.cs).
    /// </summary>
    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; } = default!;
    }
}
