using Appointment.Data;
using Appointment.Data;
using Appointment.Models;
using Appointment.Repositories;
using Appointment.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Disable HTTPS redirection for development
builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = null;
});

// Ensure Development environment is set
if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")))
{
    Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");
}

// Configure SQLite database connection
var dbPath = @"C:\dbSQLite\Lotus.db";
var dbDirectory = Path.GetDirectoryName(dbPath);

// Ensure database directory exists
if (!Directory.Exists(dbDirectory))
{
    Directory.CreateDirectory(dbDirectory);
}

// Delete old database to force recreation (development only)
// Remove this line in production
if (File.Exists(dbPath))
{
    File.Delete(dbPath);
    System.Console.WriteLine("Old database deleted. A new one will be created.");
}

var connectionString = $"Data Source={dbPath}";

builder.Services.AddDbContext<AppointmentDbContext>(options =>
    options.UseSqlite(connectionString));

// Add dependency injection for repository and service
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Appointment API",
        Version = "v1",
        Description = "A comprehensive Appointment Management API built with .NET 8 and Entity Framework Core"
    });
});

var app = builder.Build();

// Create database and apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    try
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("===== Database Initialization Starting =====");
        logger.LogInformation("Database path: {DbPath}", dbPath);
        
        var dbContext = scope.ServiceProvider.GetRequiredService<AppointmentDbContext>();
        
        // Ensure database exists
        var dbCreated = dbContext.Database.EnsureCreated();
        logger.LogInformation("Database ensure created result: {DbCreated}", dbCreated);
        
        // Get the connection
        var connection = dbContext.Database.GetDbConnection();
        logger.LogInformation("Database connection string: {ConnectionString}", connection.ConnectionString);
        
        // Ensure connection is open and test it
        await connection.OpenAsync();
        logger.LogInformation("Database connection opened successfully");
        await connection.CloseAsync();
        
        // Verify the Appointments table exists by checking if we can query it
        try
        {
            var count = await dbContext.Appointments.CountAsync();
            logger.LogInformation("? Appointments table verified. Current record count: {Count}", count);
        }
        catch (Exception tableEx)
        {
            logger.LogError(tableEx, "? Error verifying Appointments table - table may not exist");
            throw;
        }
        
        // Seed sample data if database is empty
        if (!await dbContext.Appointments.AnyAsync())
        {
            logger.LogInformation("Database is empty. Seeding sample data...");
            var sampleAppointments = new List<AppointmentItem>
            {
                new AppointmentItem 
                { 
                    Name = "Doctor Appointment", 
                    Description = "Annual physical examination",
                    AppointmentDate = DateTime.UtcNow.AddDays(5).ToString(),
                    CreatedDate = DateTime.UtcNow.ToString()
                },
                new AppointmentItem 
                { 
                    Name = "Team Meeting", 
                    Description = "Quarterly review",
                    AppointmentDate = DateTime.UtcNow.AddDays(3).ToString(),
                    CreatedDate = DateTime.UtcNow.ToString()
                },
                new AppointmentItem 
                { 
                    Name = "Client Call", 
                    Description = "Project discussion",
                    AppointmentDate = DateTime.UtcNow.AddDays(7).ToString(),
                    CreatedDate = DateTime.UtcNow.ToString()
                }
            };
            
            dbContext.Appointments.AddRange(sampleAppointments);
            var savedCount = await dbContext.SaveChangesAsync();
            logger.LogInformation("? {Count} sample appointments seeded successfully", savedCount);
        }
        else
        {
            var totalCount = await dbContext.Appointments.CountAsync();
            logger.LogInformation("Database already contains {Count} appointments", totalCount);
        }
        
        logger.LogInformation("===== Database Initialization Complete =====");
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "===== ERROR: Database Initialization Failed =====");
        logger.LogError("Exception Type: {ExceptionType}", ex.GetType().Name);
        logger.LogError("Exception Message: {Message}", ex.Message);
        throw;
    }
}

// Configure the HTTP request pipeline
app.UseDeveloperExceptionPage();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Appointment API v1");
    c.RoutePrefix = string.Empty;
});

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();
