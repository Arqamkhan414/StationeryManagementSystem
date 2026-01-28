using Microsoft.EntityFrameworkCore;
using StationeryManagementSystem.Models;
using StationeryManagementSystem.Services;
using StationeryManagementSystem.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add logging FIRST
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Enhanced DbContext configuration with detailed error logging
builder.Services.AddDbContext<StationeryDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.EnableSensitiveDataLogging(true); // Shows parameter values
    options.EnableDetailedErrors(true); // Shows detailed error messages
    options.LogTo(Console.WriteLine, LogLevel.Information); // Logs SQL to console
});

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session with secure configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.Name = ".StationeryMS.Session";
});

// Add authorization services
builder.Services.AddAuthorization();

// Register application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRequestService, RequestService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline FIRST
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Add request logging middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Request: {context.Request.Method} {context.Request.Path}");
    
    if (context.Request.Path.StartsWithSegments("/Admin"))
    {
        context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        context.Response.Headers["Pragma"] = "no-cache";
        context.Response.Headers["Expires"] = "0";
        context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    }
    await next();
});

app.UseRouting();
app.UseSession();
app.UseAuthorization();

// ✅ FIXED: Password migration code - MOVED AFTER app.UseAuthorization()
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<StationeryDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        logger.LogInformation("Starting password hash migration...");

        // Step 1: Get all users with non-empty passwords
        var allUsers = await db.Employees
            .Where(u => !string.IsNullOrEmpty(u.PasswordHash))
            .ToListAsync();

        logger.LogInformation($"Found {allUsers.Count} users with passwords");

        // Step 2: Filter for invalid BCrypt hashes (CLIENT-SIDE)
        var legacyUsers = allUsers
            .Where(u => !PasswordHelper.IsValidBCryptHash(u.PasswordHash))
            .ToList();

        logger.LogInformation($"Found {legacyUsers.Count} users with legacy password hashes");

        if (legacyUsers.Any())
        {
            foreach (var user in legacyUsers)
            {
                try
                {
                    // Store old hash for logging
                    var oldHash = user.PasswordHash;

                    // Generate new BCrypt hash from the old password
                    user.PasswordHash = PasswordHelper.GenerateHash(oldHash);

                    logger.LogInformation($"Updated password hash for user: {user.EmployeeNo}");
                }
                catch (Exception ex)
                {
                    logger.LogError($"Failed to update password for user {user.EmployeeNo}: {ex.Message}");
                }
            }

            await db.SaveChangesAsync();
            logger.LogInformation("Password migration completed successfully");
        }
        else
        {
            logger.LogInformation("No legacy passwords found to migrate");
        }
    }
    catch (Exception ex)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, $"Error during password hash conversion: {ex.Message}");
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

await app.RunAsync();