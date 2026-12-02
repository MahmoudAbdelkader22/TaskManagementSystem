using TaskManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();

// Register Infrastructure layer (EF Core DbContext + Repository Pattern via DI)
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Custom routes to handle all request scenarios
app.MapControllerRoute(
    name: "tasks-by-status",
    pattern: "tasks/status/{isCompleted:bool?}",
    defaults: new { controller = "Tasks", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tasks}/{action=Index}/{id?}");

app.MapControllers();

// Fallback route for any unmatched URLs
app.MapFallbackToController("Index", "Tasks");

app.Run();
