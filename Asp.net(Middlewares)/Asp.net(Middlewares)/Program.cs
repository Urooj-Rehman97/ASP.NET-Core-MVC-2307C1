var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

//app.Run(async (context) =>
//{
//    await context.Response.WriteAsync("ASP.NET Core MVC");
//});

app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("ASP.NET Core MVC \n");
    await next(context);
});

app.Run(async (context) =>
{
    await context.Response.WriteAsync("Custom Middlewares");
});

app.Run(async (context) =>
{
    await context.Response.WriteAsync("Custom Middlewares");
});


app.Run();
