using Assessment4.Services;
using Assessment4.Middleware;

var builder = WebApplication.CreateBuilder(args);
// Add MVC support
builder.Services.AddControllersWithViews();

// Register Custom Service for Dependency Injection
builder.Services.AddScoped<IMessageService, MessageService>();


var app = builder.Build();

// ---------------------------
// Configure Middleware Pipeline
// ---------------------------

// Custom Middleware (Logs Request Path)
app.UseMiddleware<RequestLoggingMiddleware>();

// Serve static files (CSS, JS, etc.)
app.UseStaticFiles();

app.UseRouting();

// Map Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Run the application
app.Run();
