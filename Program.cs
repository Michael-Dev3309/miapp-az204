var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () =>
{
var ambiente = Environment.GetEnvironmentVariable("AMBIENTE") ?? "no definido";
var version = "v2.0 BETA";
return Results.Content(
$"<h1>App version {version}</h1><p>AMBIENTE: {ambiente}</p>", "text/html");
});
app.Run();