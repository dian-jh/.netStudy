using MiddleWire1;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

//app.Run();

app.Map("/test", async (pipeBuilder) =>
{
    pipeBuilder.Use(async(context, next) =>
    {
        context.Response.ContentType = "text/html";
        context.Response.WriteAsync("1 start <br/>");
        await next.Invoke();
        context.Response.WriteAsync("1 end <br/>");
    });
    pipeBuilder.Use(async (context, next) =>
    {
        context.Response.WriteAsync("2 start <br/>");
        await next.Invoke();
        context.Response.WriteAsync("2 end <br/>");
    });
    pipeBuilder.UseMiddleware<Test1Middleware>();
    pipeBuilder.Run(async context =>
    {
        context.Response.WriteAsync("Run <br/>");
        dynamic? obj = context.Items["BodyJson"];
        if(obj.ValueKind != JsonValueKind.Null)
        {
            context.Response.WriteAsync($"{obj} <br/>");
        }
    });
});

app.Run();
