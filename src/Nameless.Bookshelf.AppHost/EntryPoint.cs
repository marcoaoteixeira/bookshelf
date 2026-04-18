using Nameless.Bookshelf.AppHost.Configs;

namespace Nameless.Bookshelf.AppHost;

public static class EntryPoint {
    public static void Main(string[] args) {
        var builder = DistributedApplication.CreateBuilder(args);

        var api = builder.CreateApi();
        var frontend = builder.CreateFrontend();

        frontend.WithReference(api)
                .WaitFor(api);

        builder.Build().Run();
    }
}