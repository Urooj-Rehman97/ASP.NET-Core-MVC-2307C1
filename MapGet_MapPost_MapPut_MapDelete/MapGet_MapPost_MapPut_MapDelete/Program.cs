var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.Map("/", () => "Hello World!");
app.MapGet("/", () => "Hello World! - Get Method");
app.MapPost("/", () => "Hello World! - Post Method");
app.MapPut("/", () => "Hello World! - Put Method");
app.MapDelete("/", () => "Hello World! - Delete Method");


app.Run();
