using MarquitoUtils.Main.Common.Tools;
using MarquitoUtils.Main.Sql.Context;
using MarquitoUtils.Web.React.Startup;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace MarquitoUtils.Web.React.Extensions;

// Adds common Aspire services: service discovery, resilience, health checks, and OpenTelemetry.
// This project should be referenced by each service project in your solution.
// To learn more about using this project, see https://aka.ms/aspire/service-defaults
public static class HostingExtensions
{
    private const string HealthEndpointPath = "/health";
    private const string AlivenessEndpointPath = "/alive";

    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.ConfigureOpenTelemetry();

        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // Turn on resilience by default
            http.AddStandardResilienceHandler();

            // Turn on service discovery by default
            http.AddServiceDiscovery();
        });

        // Uncomment the following to restrict the allowed schemes for service discovery.
        // builder.Services.Configure<ServiceDiscoveryOptions>(options =>
        // {
        //     options.AllowedSchemes = ["https"];
        // });

        return builder;
    }

    public static TBuilder ConfigureOpenTelemetry<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
            })
            .WithTracing(tracing =>
            {
                tracing.AddSource(builder.Environment.ApplicationName)
                    .AddAspNetCoreInstrumentation(tracing =>
                        // Exclude health check requests from tracing
                        tracing.Filter = context =>
                            !context.Request.Path.StartsWithSegments(HealthEndpointPath)
                            && !context.Request.Path.StartsWithSegments(AlivenessEndpointPath)
                    )
                    // Uncomment the following line to enable gRPC instrumentation (requires the OpenTelemetry.Instrumentation.GrpcNetClient package)
                    //.AddGrpcClientInstrumentation()
                    .AddHttpClientInstrumentation();
            });

        builder.AddOpenTelemetryExporters();

        return builder;
    }

    private static TBuilder AddOpenTelemetryExporters<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        var useOtlpExporter = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

        if (useOtlpExporter)
        {
            builder.Services.AddOpenTelemetry().UseOtlpExporter();
        }

        // Uncomment the following lines to enable the Azure Monitor exporter (requires the Azure.Monitor.OpenTelemetry.AspNetCore package)
        //if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
        //{
        //    builder.Services.AddOpenTelemetry()
        //       .UseAzureMonitor();
        //}

        return builder;
    }

    public static TBuilder AddDefaultHealthChecks<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddHealthChecks()
            // Add a default liveness check to ensure app is responsive
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        return builder;
    }

    public static IApplicationBuilder MapDefaultEndpoints(this IApplicationBuilder app)
    {
        // Adding health checks endpoints to applications in non-development environments has security implications.
        // See https://aka.ms/aspire/healthchecks for details before enabling these endpoints in non-development environments.
        var environment = app.ApplicationServices.GetService<IWebHostEnvironment>();
        if (environment?.IsDevelopment() == true)
        {
            // All health checks must pass for app to be considered ready to accept traffic after starting
            app.UseHealthChecks(HealthEndpointPath);

            // Only health checks tagged with the "live" tag must pass for app to be considered alive
            app.UseHealthChecks(AlivenessEndpointPath, new HealthCheckOptions
            {
                Predicate = r => r.Tags.Contains("live")
            });
        }

        return app;
    }

    public static WebApplicationBuilder UseStartup<TStartup, DBContext>(this WebApplicationBuilder builder)
        where DBContext : DefaultDbContext
        where TStartup : DefaultDbStartup<DBContext>
    {
        TStartup startup = Activator.CreateInstance(typeof(TStartup), builder) as TStartup;

        if (Utils.IsNull(startup))
        {
            throw new InvalidOperationException($"Could not create an instance of {typeof(TStartup).FullName}.");
        }

        var configureServicesMethod = typeof(TStartup).GetMethod("ConfigureServices");
        if (Utils.IsNull(configureServicesMethod))
        {
            throw new InvalidOperationException($"Could not find a method named 'ConfigureServices' in {typeof(TStartup).FullName}.");
        }

        configureServicesMethod.Invoke(startup, new object[] { builder.Services });

        return builder;
    }

    public static WebApplicationBuilder UseStartup<TStartup>(this WebApplicationBuilder builder)
        where TStartup : DefaultStartup
    {
        TStartup startup = Activator.CreateInstance(typeof(TStartup), builder) as TStartup;

        if (Utils.IsNull(startup))
        {
            throw new InvalidOperationException($"Could not create an instance of {typeof(TStartup).FullName}.");
        }

        var configureServicesMethod = typeof(TStartup).GetMethod("ConfigureServices");
        if (Utils.IsNull(configureServicesMethod))
        {
            throw new InvalidOperationException($"Could not find a method named 'ConfigureServices' in {typeof(TStartup).FullName}.");
        }

        configureServicesMethod.Invoke(startup, new object[] { builder.Services });

        return builder;
    }
}
