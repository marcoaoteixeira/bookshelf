namespace Nameless.Bookshelf.Api.UseCases.HelloWorld;

public static class HelloWorldEndpoint {
    extension(IEndpointRouteBuilder self) {
        public void MapHelloWorld() {
            self.MapGet("/hello-world", () => TypedResults.Ok("Hello World!!!"));
        }
    }
}
