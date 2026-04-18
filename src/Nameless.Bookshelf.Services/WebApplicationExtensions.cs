using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

namespace Nameless.Bookshelf.Services;

public static class WebApplicationExtensions {
    extension(WebApplication self) {
        public WebApplication MapHealthChecksEndpoints() {
            // Adding health checks endpoints to applications in non-development environments has security implications.
            // See https://aka.ms/dotnet/aspire/healthchecks for details before enabling these endpoints in non-development environments.
            if (self.Environment.IsProduction()) {
                return self;
            }

            // All health checks must pass for app to be considered ready to accept traffic after starting
            self.MapHealthChecks(ServiceConstants.HealthEndpointPath);

            // Only health checks tagged with the "live" tag must pass for app to be considered alive
            self.MapHealthChecks(ServiceConstants.AlivenessEndpointPath, new HealthCheckOptions {
                Predicate = r => r.Tags.Contains("live")
            });

            return self;
        }
    }
}
