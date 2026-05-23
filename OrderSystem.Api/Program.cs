// OrderSystem.API/Program.cs
using Microsoft.EntityFrameworkCore;
using OrderSystem.API.Extensions;
using OrderSystem.API.Middleware;
using OrderSystem.Application.Common;
using OrderSystem.Infrastructure;
using Serilog;
using System.Reflection;
using System.IO;

// Configure Serilog early so startup errors are captured
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog
    builder.Host.UseSerilog((context, services, config) =>
        config
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console());

    // Application layers
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // API services
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    // Register Swagger generation without referencing OpenAPI model types here
    builder.Services.AddSwaggerGen();
    builder.Services.AddJwtAuthentication(builder.Configuration);

    // CORS — allow all in dev
    builder.Services.AddCors(options =>
        options.AddPolicy("AllowAll", policy =>
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader()));

    var app = builder.Build();

    // Diagnostic: log assemblies and output files to help diagnose FileNotFoundException from Npgsql provider
    try
    {
        Log.Debug("App base directory: {BaseDir}", AppContext.BaseDirectory);
        var files = Directory.GetFiles(AppContext.BaseDirectory);
        foreach (var f in files)
        {
            Log.Debug("Output file: {File}", f);
        }

        var loaded = AppDomain.CurrentDomain.GetAssemblies();
        foreach (var a in loaded)
        {
            Log.Debug("Loaded assembly: {Name}, Location: {Location}", a.GetName().Name, a.Location);
        }

        try
        {
            var asm = Assembly.Load("Npgsql.EntityFrameworkCore.PostgreSQL");
            Log.Debug("Loaded Npgsql EF assembly: {Asm}", asm.FullName);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to load Npgsql.EntityFrameworkCore.PostgreSQL assembly.");
        }
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Diagnostics collection failed.");
    }

    // Middleware pipeline — ORDER MATTERS
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<RequestLoggingMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Order System API v1");
            c.RoutePrefix = string.Empty; // Swagger at root
        });
    }

    app.UseCors("AllowAll");
    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    // Auto-run migrations on startup in development
    if (app.Environment.IsDevelopment())
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider
                .GetRequiredService<OrderSystem.Infrastructure.Persistence.AppDbContext>();
            await db.Database.MigrateAsync();
            Log.Information("Database migrations applied.");
        }
        catch (Exception ex)
        {
            // Log detailed exception so missing assembly or provider issues are visible
            Log.Error(ex, "Failed to apply database migrations.");
            throw;
        }
    }

    Log.Information("Order System API starting...");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed.");
}
finally
{
    await Log.CloseAndFlushAsync();
}