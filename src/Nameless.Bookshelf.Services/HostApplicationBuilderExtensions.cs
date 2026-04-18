using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Nameless.Bookshelf.Services;

public static class HostApplicationBuilderExtensions {
    extension<THostApplicationBuilder>(THostApplicationBuilder self)
        where THostApplicationBuilder : IHostApplicationBuilder {

        public THostApplicationBuilder RegisterAspireServices() {
            self.RegisterOpenTelemetry();

            self.RegisterHealthChecks();

            self.Services.AddServiceDiscovery();

            self.Services.ConfigureHttpClientDefaults(http =>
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

            return self;
        }

        public THostApplicationBuilder RegisterOpenTelemetry() {
            self.Logging.AddOpenTelemetry(logging =>
            {
                logging.IncludeFormattedMessage = true;
                logging.IncludeScopes = true;
            });

            self.Services.AddOpenTelemetry()
                .WithMetrics(metrics => {
                    metrics.AddAspNetCoreInstrumentation()
                           .AddHttpClientInstrumentation()
                           .AddRuntimeInstrumentation();
                })
                .WithTracing(tracing => {
                    tracing.AddSource(self.Environment.ApplicationName)
                           .AddAspNetCoreInstrumentation(tracing =>
                               // Exclude health check requests from tracing
                               tracing.Filter = context =>
                                   !context.Request.Path.StartsWithSegments(ServiceConstants.HealthEndpointPath)
                                   && !context.Request.Path.StartsWithSegments(ServiceConstants.AlivenessEndpointPath)
                           )
                           // Uncomment the following line to enable gRPC instrumentation (requires the OpenTelemetry.Instrumentation.GrpcNetClient package)
                           //.AddGrpcClientInstrumentation()
                           .AddHttpClientInstrumentation();
                });

            self.RegisterOpenTelemetryExporters();

            return self;
        }

        public THostApplicationBuilder RegisterHealthChecks() {
            self.Services.AddHealthChecks()
                   // Add a default liveness check to ensure app is responsive
                   .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

            return self;
        }

        private void RegisterOpenTelemetryExporters() {
            var otlpEndpoint = self.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
            if (!string.IsNullOrWhiteSpace(otlpEndpoint)) {
                self.Services.AddOpenTelemetry().UseOtlpExporter();
            }

            // Uncomment the following lines to enable the Azure Monitor exporter (requires the Azure.Monitor.OpenTelemetry.AspNetCore package)
            //if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
            //{
            //    builder.Services.AddOpenTelemetry()
            //       .UseAzureMonitor();
            //}
        }
    }
}
