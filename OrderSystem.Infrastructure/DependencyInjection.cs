// OrderSystem.Infrastructure/DependencyInjection.cs
namespace OrderSystem.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Notifications;
using Payments;
using Persistence;
using Persistence.Repositories;
using Polly;
using Polly.Extensions.Http;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Postgres"),
                npgsql => npgsql.MigrationsAssembly(
                    typeof(AppDbContext).Assembly.FullName)));

        // Unit of Work and Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IWebhookOutboxRepository, WebhookOutboxRepository>();
        services.AddScoped<IMerchantRepository, MerchantRepository>();

        // Paystack options
        services.Configure<PaystackOptions>(
            configuration.GetSection(PaystackOptions.SectionName));

        // Paystack HTTP client with Polly retry policy
        services.AddHttpClient<IPaymentProvider, PaystackProvider>(client =>
        {
            var options = configuration
                .GetSection(PaystackOptions.SectionName)
                .Get<PaystackOptions>() ?? new PaystackOptions();

            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.DefaultRequestHeaders.Add(
                "Authorization",
                $"Bearer {options.SecretKey}");
            client.DefaultRequestHeaders.Add(
                "Accept", "application/json");
        })
        .AddPolicyHandler(GetRetryPolicy())
        .AddPolicyHandler(GetCircuitBreakerPolicy());

        // Email
        services.Configure<EmailOptions>(
            configuration.GetSection(EmailOptions.SectionName));
        services.AddScoped<IEmailService, EmailService>();

        return services;
    }

    // Retry 3 times with exponential backoff — 2s, 4s, 8s
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        => HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (outcome, timespan, attempt, _) =>
                    Console.WriteLine(
                        $"[Polly] Retry {attempt} after {timespan.TotalSeconds}s. " +
                        $"Reason: {outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()}"));

    // Open circuit after 5 failures, reset after 30 seconds
    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        => HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (_, duration) =>
                    Console.WriteLine(
                        $"[Polly] Circuit breaker OPEN for {duration.TotalSeconds}s."),
                onReset: () =>
                    Console.WriteLine("[Polly] Circuit breaker RESET."));
}