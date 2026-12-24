using Employee_Management_System.Data;
using Employee_Management_System.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<StaffAccess>();
builder.Services.AddSingleton<AnnouncementFeed>();

var presentation = builder.Environment.IsEnvironment("Presentation");
if (presentation)
{
    const string databaseName = "employee_system_sample";
    const string userName = "presentation_app";

    var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Employee_System_Sample", "connection.json");
    if (!File.Exists(path))
        throw new InvalidOperationException("The local Presentation database has not been provisioned.");

    // Editors can keep the local settings file open for writing. Read it without taking an exclusive writer lock.
    using var connectionSettings = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    using var settings = System.Text.Json.JsonDocument.Parse(connectionSettings);
    var options = settings.RootElement;
    if (options.GetProperty("port").GetInt32() != LocalSampleMySql.Port ||
        options.GetProperty("database").GetString() != databaseName ||
        options.GetProperty("username").GetString() != userName)
        throw new InvalidOperationException("Presentation database settings do not match the isolated local instance.");

    var safeConnection = new System.Data.Common.DbConnectionStringBuilder
    {
        ["Server"] = "127.0.0.1",
        ["Port"] = LocalSampleMySql.Port,
        ["Database"] = databaseName,
        ["User ID"] = userName,
        ["Password"] = options.GetProperty("password").GetString()!,
        ["Connection Timeout"] = 4
    };
    builder.Configuration["ConnectionStrings:EmsDatabase"] = safeConnection.ConnectionString;
}

var mysqlConnection = builder.Configuration.GetConnectionString("EmsDatabase");
if (string.IsNullOrWhiteSpace(mysqlConnection))
    throw new InvalidOperationException(
        "Configure ConnectionStrings:EmsDatabase using dotnet user-secrets before using the EMS database.");

builder.Services.AddDbContextFactory<EmsDbContext>(options => options.UseMySQL(mysqlConnection));
builder.Services.AddSingleton<PeopleStore>();
builder.Services.AddSingleton<StaffRegistration>();
builder.Services.AddSingleton<PasswordRecovery>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("password-recovery", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10)
            }));
});

var keyPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", presentation ? "presentation-keys" : "keys");
var keyDirectory = Directory.CreateDirectory(keyPath);
builder.Services.AddDataProtection().PersistKeysToFileSystem(keyDirectory);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Events.OnValidatePrincipal = async context =>
        {
            var principal = context.Principal!;
            var db = context.HttpContext.RequestServices.GetRequiredService<EmsDbContext>();
            if (!int.TryParse(principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id)
                || await db.UserAccounts.FindAsync(id) is not { } account
                || !principal.IsInRole(account.Role)
                || (account.Role == "Staff" && principal.FindFirst(PeopleStore.PasswordVersionClaim)?.Value != PeopleStore.PasswordVersion(account))
                || (account.Role == "Staff" && !PeopleStore.IsTestStaff(account) && !await db.Employees.AnyAsync(e => e.Id == account.EmployeeId && e.Status != "Inactive"))
                || principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value != account.Email)
                context.RejectPrincipal();
        };
        if (presentation) options.Cookie.Name = "EmployeeSystem.Presentation";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization(options => options.AddPolicy("Admin", policy => policy.RequireRole("Admin")));

var app = builder.Build();

if (args.Contains("--verify-database", StringComparer.OrdinalIgnoreCase))
{
    try
    {
        var factory = app.Services.GetRequiredService<IDbContextFactory<EmsDbContext>>();
        using var db = factory.CreateDbContext();
        var connection = db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SHOW TABLES";
        using var reader = command.ExecuteReader();
        var tables = new List<string>();
        while (reader.Read())
            tables.Add(reader.GetString(0));

        Console.WriteLine("MySQL connection successful; verification ran read-only queries.");
        Console.WriteLine("Tables: " + string.Join(", ", tables));
        return;
    }
    catch (Exception exception)
    {
        var providerCode = exception.GetType().GetProperty("Number")?.GetValue(exception)?.ToString() ?? "n/a";
        var sqlState = exception.GetType().GetProperty("SqlState")?.GetValue(exception)?.ToString() ?? "n/a";
        Console.Error.WriteLine(
            $"MySQL verification failed ({exception.GetType().Name}, provider code {providerCode}, SQL state {sqlState}). Check the database, ems_app account, and saved password. Password values are not displayed.");
        Environment.ExitCode = 1;
        return;
    }
}

if (args.Contains("--setup-database", StringComparer.OrdinalIgnoreCase))
{
    try
    {
        var factory = app.Services.GetRequiredService<IDbContextFactory<EmsDbContext>>();
        PeopleStore.SetupDatabase(factory, app.Environment);
        Console.WriteLine(
            "Database setup completed. Existing rows were preserved; legacy JSON import runs only when all application tables are empty.");
        return;
    }
    catch (Exception exception)
    {
        var providerCode = exception.GetType().GetProperty("Number")?.GetValue(exception)?.ToString() ?? "n/a";
        Console.Error.WriteLine(
            $"Database setup failed ({exception.GetType().Name}, provider code {providerCode}). Password values are not displayed.");
        Environment.ExitCode = 1;
        return;
    }
}

if (presentation && OperatingSystem.IsWindows())
    await LocalSampleMySql.EnsureRunningAsync();

if (presentation)
    app.Use(async (context, next) =>
    {
        var remote = context.Connection.RemoteIpAddress;
        if (remote is null || !System.Net.IPAddress.IsLoopback(remote.IsIPv4MappedToIPv6 ? remote.MapToIPv4() : remote))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        await next(context);
    });

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
