using Projects;

namespace Nameless.Bookshelf.AppHost.Configs;

internal static class ApiConfig {
    extension(IDistributedApplicationBuilder self) {
        internal IResourceBuilder<ProjectResource> CreateApi() {
            return self.AddProject<Nameless_Bookshelf_Api>("api")
                       .WithHttpHealthCheck("/health");
        }
    }
}
