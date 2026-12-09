
using AspNetAssignments.WeatherApi.Services;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace AspNetAssignments.WeatherApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddHttpClient<IOpenMeteoClient, OpenMeteoClient>(client =>
        {
            client.BaseAddress = new Uri("https://api.open-meteo.com/");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        })
            .AddResilienceHandler("open-meteo-pipeline", pipeline =>
            {
                pipeline.AddTimeout(TimeSpan.FromSeconds(10));
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    Delay = TimeSpan.FromMilliseconds(500),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    OnRetry = args =>
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"[Polly Retry] Try# {args.AttemptNumber + 1}. " +
                            $"Message: {args.Outcome.Exception?.Message ?? args.Outcome.Result?.StatusCode.ToString()}");
                        Console.ResetColor();
                        return ValueTask.CompletedTask;
                    }
                });
                pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    FailureRatio = 0.5,
                    MinimumThroughput = 5,
                    BreakDuration = TimeSpan.FromSeconds(15),
                    OnOpened = _ =>
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[Polly Circuit Breacker] Security is work");
                        Console.ResetColor();
                        return ValueTask.CompletedTask;
                    }
                });
                pipeline.AddTimeout(TimeSpan.FromSeconds(3));
            });

        builder.Services.AddHttpClient<IGeocodingClient, GeocodingClient>(client =>
        {
            client.BaseAddress = new Uri("https://geocoding-api.open-meteo.com/");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        })
            .AddResilienceHandler("open-meteo-geocoding-pipeline", pipeline =>
            {
                pipeline.AddTimeout(TimeSpan.FromSeconds(10));
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    Delay = TimeSpan.FromMilliseconds(500),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    OnRetry = args =>
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"[Polly Geocoding Retry] Try# {args.AttemptNumber + 1}. " +
                            $"Message: {args.Outcome.Exception?.Message ?? args.Outcome.Result?.StatusCode.ToString()}");
                        Console.ResetColor();
                        return ValueTask.CompletedTask;
                    }
                });
                pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    FailureRatio = 0.5,
                    MinimumThroughput = 5,
                    BreakDuration = TimeSpan.FromSeconds(15),
                    OnOpened = _ =>
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[Polly Geocoding Circuit Breaker] Security is work");
                        Console.ResetColor();
                        return ValueTask.CompletedTask;
                    }
                });
                pipeline.AddTimeout(TimeSpan.FromSeconds(3));
            });



        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
