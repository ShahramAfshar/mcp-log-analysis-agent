
using LogAgent.Contracts;
using LogAgent.McpServer.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace LogAgent.McpServer;



public class Program
{
    public static void Main(string[] args)
    {

        var builder = WebApplication.CreateBuilder(args);

        // Logging (می‌توانی بعداً Serilog اضافه کنی)
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();

        // DI
        builder.Services.AddSingleton<ILogProvider, FakeLogProvider>();

        // Health Checks
        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("OK"));

        // CORS (در صورت نیاز)
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        var app = builder.Build();

        app.UseCors();

        // Health endpoint
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                var payload = new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(e => new
                    {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        description = e.Value.Description
                    })
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        });

        // نسخه ساده MCP‑like Tools Discovery
        app.MapGet("/tools", () =>
        {
            var tools = new[]
            {
        new
        {
            name = "GetLogs",
            description = "Returns application logs for a specified service within a requested time range.",
            parameters = new
            {
                serviceName = "string",
                minutesAgo = "int"
            }
        }
    };

            return Results.Ok(tools);
        });

        // Endpoint اصلی GetLogs (API)
        app.MapPost("/tools/GetLogs", async (
            GetLogsRequest request,
            ILogProvider logProvider,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("GetLogs");

            if (string.IsNullOrWhiteSpace(request.ServiceName))
                return Results.BadRequest(new { error = "serviceName is required." });

            if (request.MinutesAgo <= 0)
                return Results.BadRequest(new { error = "minutesAgo must be greater than zero." });

            try
            {
                logger.LogInformation("GetLogs called for {Service} in last {Minutes} minutes.",
                    request.ServiceName, request.MinutesAgo);

                var result = await logProvider.GetLogsAsync(request.ServiceName, request.MinutesAgo, ct);

                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while getting logs for {Service}.", request.ServiceName);
                return Results.Problem(
                    title: "Failed to retrieve logs.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        app.Run();
    }
}
