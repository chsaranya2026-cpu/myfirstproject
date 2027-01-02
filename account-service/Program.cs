var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async () =>
    Results.Content(await File.ReadAllTextAsync("index.html"), "text/html"));
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
