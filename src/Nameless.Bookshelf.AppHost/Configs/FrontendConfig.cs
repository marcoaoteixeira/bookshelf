using Aspire.Hosting.JavaScript;

namespace Nameless.Bookshelf.AppHost.Configs;

internal static class FrontendConfig {
    private const string SERVICE_NAME = "frontend";
    private const string RELATIVE_DIRECTORY_PATH = "../Nameless.Bookshelf.Frontend";
    private const string HEALTH_CHECK_URL = "/health";

    extension(IDistributedApplicationBuilder self) {
        internal IResourceBuilder<JavaScriptAppResource> CreateFrontend() {
            return self.AddJavaScriptApp(SERVICE_NAME, RELATIVE_DIRECTORY_PATH)
                       .WithHttpEndpoint(env: "PORT")
                       .WithHttpHealthCheck(path: HEALTH_CHECK_URL)
                       .WithExternalHttpEndpoints();
        }
    }
}
