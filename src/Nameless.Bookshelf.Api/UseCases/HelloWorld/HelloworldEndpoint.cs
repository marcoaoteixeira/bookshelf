namespace Nameless.Bookshelf.Api.UseCases.HelloWorld;

public static class HelloWorldEndpoint {
    extension(IEndpointRouteBuilder self) {
        public IEndpointRouteBuilder MapHelloWorld() {
            self.MapGet("/hello-world", () => TypedResults.Ok("Hello World!!!"));
            return self;
        }
    }
}
