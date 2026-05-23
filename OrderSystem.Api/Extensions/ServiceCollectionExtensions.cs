// OrderSystem.API/Extensions/ServiceCollectionExtensions.cs
namespace OrderSystem.API.Extensions;

using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
// Swagger/OpenAPI types are not referenced here to avoid build-time dependency on Swashbuckle
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using OrderSystem.API.Models;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("Jwt"); 
        var key = jwtSection["Key"] 
            ?? throw new InvalidOperationException("JWT Key is not configured."); 
        var issuer = jwtSection["Issuer"] 
            ?? throw new InvalidOperationException("JWT Issuer is not configured."); 
        var audience = jwtSection["Audience"] 
            ?? throw new InvalidOperationException("JWT Audience is not configured."); 

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, 
                ValidateAudience = true, 
                ValidateLifetime = true, 
                ValidateIssuerSigningKey = true, 
                ValidIssuer = issuer, 
                ValidAudience = audience, 
                IssuerSigningKey = new SymmetricSecurityKey( 
                    Encoding.UTF8.GetBytes(key)), 
                ClockSkew = TimeSpan.Zero  // no tolerance on expiry 
            };

            // Return JSON error responses instead of HTML
            options.Events = new JwtBearerEvents
            {
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = 401;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(
                        ApiResponse.Fail("Unauthorized. Please provide a valid token."));
                },
                OnForbidden = async context =>
                {
                    context.Response.StatusCode = 403;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(
                        ApiResponse.Fail("Forbidden. You do not have access to this resource."));
                }
            };
        });

        return services;
    }

    public static IServiceCollection AddSwaggerWithJwt(
        this IServiceCollection services)
    {
        // Configure Swagger in Program.cs or where Swashbuckle is available.
        // This method intentionally avoids referencing OpenApi types so the project
        // can build even if Swashbuckle is not present in the compilation context.

        return services;
    }
}